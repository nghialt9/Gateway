using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using Timer = System.Timers.Timer;

namespace Plugins.CMSGateway.Business
{
    public static class PaymentPlanBusiness
    {

        // --- Configs / tuning ---
        private const int MaxParallel = 10;
        private const byte DefaultRetryCount = 3;
        private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(1);
        private static readonly ThreadLocal<Random> Rng =
            new ThreadLocal<Random>(() =>
                new Random(unchecked(Environment.TickCount * 31 + Thread.CurrentThread.ManagedThreadId)));

        // Gate for concurrent work
        private static readonly SemaphoreSlim WorkerGate = new SemaphoreSlim(MaxParallel, MaxParallel);

        // Timer to poll cache
        internal static readonly Timer TimerProcessData;

        static PaymentPlanBusiness()
        {
            TimerProcessData = new Timer(PollInterval.TotalMilliseconds)
            {
                AutoReset = true,
                Enabled = true
            };
            TimerProcessData.Elapsed += Process;
            LogController.LogInfo("TimerProcessData started.");
        }

        public static void Initialize() { /* reserved */ }

        private static string FormatNextAttempt(TimeSpan delay) =>
            DateTime.Now.Add(delay).ToString(PatternEnum.DateTime);

        private static TimeSpan ComputeBackOff(int remainingRetries)
        {
            // Exponential backOff với jitter nhẹ
            int attemptIndex = Math.Max(0, DefaultRetryCount - remainingRetries);   // 0,1,2,...
            double baseMinutes = Math.Pow(2, attemptIndex);                         // 1,2,4,...
            double jitter = Rng.Value.NextDouble();                                 // 0..1

            // equal jitter: tối thiểu 50% base, tối đa 100% base
            return TimeSpan.FromMinutes(baseMinutes / 2.0 + jitter * (baseMinutes / 2.0));
        }

        //tránh 2 luồng xử lý cùng một key
        private sealed class Gate
        {
            internal readonly SemaphoreSlim Sem = new SemaphoreSlim(1, 1);
            internal int RefCount; // số holder + waiter
        }

        private static readonly ConcurrentDictionary<string, Gate> KeyGates =
            new ConcurrentDictionary<string, Gate>(StringComparer.Ordinal);

        private static void WithKeyGate(string key, Action work)
        {
            var gate = KeyGates.GetOrAdd(key, _ => new Gate());
            Interlocked.Increment(ref gate.RefCount);   // có thêm 1 bên dùng khóa này

            gate.Sem.Wait();                            // vào vùng tới hạn
            try
            {
                work();
            }
            finally
            {
                gate.Sem.Release();                     // nhả cho waiter tiếp theo (nếu có)

                // giảm ref; nếu không còn ai (==0) thì mới gỡ và Dispose semaphore
                if (Interlocked.Decrement(ref gate.RefCount) == 0)
                {
                    Gate removed;
                    if (KeyGates.TryRemove(key, out removed) && ReferenceEquals(removed, gate))
                    {
                        removed.Sem.Dispose();
                    }
                }
            }
        }

        private static void FireAndForgetKeyed(string key, Action action)
        {
            _ = Task.Run(async () =>
            {
                string token = null;
                try
                {
                    // 1) lấy khoá phân tán theo key (nếu node khác đã giữ thì bỏ qua)
                    if (!RedisDistributedLock.TryAcquire($"pp:{key}", out token))
                    {
                        LogController.LogInfo($"Skip {key} because distributed lock is held.");
                        return;
                    }

                    // 2) giới hạn song song trong tiến trình như cũ
                    await WorkerGate.WaitAsync().ConfigureAwait(false);
                    try
                    {
                        // 3) khoá in-process để tránh 2 task cùng key trong cùng node
                        WithKeyGate(key, action);
                    }
                    finally
                    {
                        WorkerGate.Release();
                    }
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                }
                finally
                {
                    // 4) nhả khoá phân tán
                    if (!string.IsNullOrEmpty(token))
                        RedisDistributedLock.Release($"pp:{key}", token);
                }
            });
        }

        private static void Process(object _, ElapsedEventArgs __)
        {
            // Avoid reentrancy
            TimerProcessData.Stop();
            LogController.LogInfo("TimerProcessData.Stop()");

            try
            {
                ProcessPaymentPlanCreates();
                ProcessPaymentPlanCancels();
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            finally
            {
                TimerProcessData.Start();
                LogController.LogInfo("TimerProcessData.Start()");
            }
        }

        // ---------------------------
        // CREATE FLOW
        // ---------------------------
        private static void ProcessPaymentPlanCreates()
        {
            List<PaymentPlanCreate> creates = CacheBase.Receive<PaymentPlanCreate>()
                .Where(i => i.TimesRetry > 0 && i.ExecuteAt <= DateTime.Now)
                .ToList();

            LogController.LogInfo($"dpPlanCreates count={creates.Count}");

            foreach (var item in creates)
            {
                // Fire-and-forget under throttle
                FireAndForgetKeyed(item.Key, () =>
                {
                    try
                    {
                        CMSPaymentPlanCreateDPP(item.RequestId, item.PaymentPlanData, --item.TimesRetry, item.Key);
                    }
                    catch (Exception ex)
                    {
                        LogController.LogError(new Exception($"CreateDPP failed for key={item?.Key}", ex));
                    }
                });

            }
        }

        // ---------------------------
        // CANCEL FLOW
        // ---------------------------
        private static void ProcessPaymentPlanCancels()
        {
            List<PaymentPlanRefund> cancels = CacheBase.Receive<PaymentPlanRefund>()
                .Where(i => i.TimesRetry > 0 && i.ExecuteAt <= DateTime.Now)
                .ToList();

            LogController.LogInfo($"dpPlanCancels count={cancels.Count}");

            foreach (var item in cancels)
            {
                FireAndForgetKeyed(item.Key, () =>
                {
                    try
                    {
                        CMSPaymentPlanCancelDPP(item.RequestId, item.PaymentPlanRefundData, --item.TimesRetry, item.Key);
                    }
                    catch (Exception ex)
                    {
                        LogController.LogError(new Exception($"CancelDPP failed for key={item?.Key}", ex));
                    }
                });
            }
        }

        public static bool CMSPaymentPlanCreate(string requestId, PaymentPlanRequest requestData, out string responseMessage, out string responseCode)
        {
            responseMessage = responseCode = string.Empty;
            try
            {
                if (CustomerContext.IsExistAccount(requestId, requestData.AccountNumber) == false)
                {
                    responseCode = InstalmentCodeEnum.InvalidAccount;
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return false;
                }

                List<PaymentPlanData> paymentPlanDatas;
                string key = $"{requestData.AccountNumber}-{requestData.OrderId}";

                // Retry flow
                if (requestData.IsRetry)
                {
                    PaymentPlanCreate dpPlanCreate = CacheBase.Receive<PaymentPlanCreate>(key);
                    if (dpPlanCreate != null && dpPlanCreate.PaymentPlanData.Any())
                    {
                        paymentPlanDatas = dpPlanCreate.PaymentPlanData;
                    }
                    else
                    {
                        PaymentContext.CMSPaymentPlanQuery(requestData, out paymentPlanDatas);
                    }

                    WithKeyGate(key, () => CMSPaymentPlanCreateDPP(requestId, paymentPlanDatas, key: key));

                    return true;
                }

                // New flow
                if (PaymentContext.CMSPaymentPlanQuery(requestData, out paymentPlanDatas))
                {
                    responseCode = InstalmentCodeEnum.DupOrderId;
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return false;
                }

                if (IsDuplicateSubOrderId(requestData.OrderInfo, out responseCode))
                {
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return false;
                }

                if (requestData.OrderInfo.Any(o => o.Amount == 0))
                {
                    responseCode = InstalmentCodeEnum.InvalidAmountTerms;
                    responseMessage = string.Format(InstalmentCodeEnum.GetDescription(responseCode), "Amount");
                    return false;
                }

                if (PaymentContext.CMSPaymentPlanCreate(requestData, out paymentPlanDatas, out responseMessage) == false)
                {
                    return false;
                }

                FireAndForgetKeyed(key, () => CMSPaymentPlanCreateDPP(requestId, paymentPlanDatas, key: key));

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool CMSPaymentPlanCreateDPP(string requestId, List<PaymentPlanData> paymentPlanDatas, byte timesRetry = 0, string key = null)
        {
            bool result;
            bool isNew = FunctionBase.IsNullOrWhiteSpace(key);
            string accountNumber = paymentPlanDatas[0].AccountNumber, orderId = paymentPlanDatas[0].OrderId;

            try
            {
                PaymentPlanCreate planCache = new PaymentPlanCreate();
                if (isNew)
                {
                    key = $"{accountNumber}-{orderId}";
                    planCache.PaymentPlanData = paymentPlanDatas;
                    CacheBase.Insert(key, planCache);
                }

                foreach (PaymentPlanData paymentPlanData in paymentPlanDatas.Where(i => i.IsDpp == false))
                {
                    string operId = string.Empty;
                    if (CustomerContext.IsPayment(paymentPlanData.OrderId, paymentPlanData.SubOrderId))
                    {
                        result = true;
                    }
                    else
                    {
                        OperationRequest request = new OperationRequest
                        {
                            AccountNumber = paymentPlanData.AccountNumber,
                            Amount = paymentPlanData.Amount,
                            OriginatorRefnum = paymentPlanData.SubOrderId,
                            NetworkRefnum = paymentPlanData.OrderId,
                            OperCount = paymentPlanData.Tenor,
                            Type = OperationTypeEnum.DPP_PURCHASE
                        };

                        result = new CMSSoapService(requestId).OperationRequest(request, out operId);
                    }

                    if (result)
                    {
                        PaymentContext.CMSPaymentPlanUpdate(paymentPlanData.PaymentPlanId, operId);
                        paymentPlanData.IsDpp = true;
                        paymentPlanData.OperId = operId;
                    }
                }

                result = paymentPlanDatas.All(p => p.IsDpp);

                if (result)
                {
                    result = CustomerContext.UpdatePaymentPlanDPP(requestId, orderId, accountNumber, out List<PaymentPlanData> planDatas);
                    if (result)
                    {
                        //Update DPPID 
                        foreach (PaymentPlanData paymentPlanData in paymentPlanDatas.Where(p => FunctionBase.IsNullOrWhiteSpace(p.DppId)))
                        {
                            PaymentPlanData match = planDatas.Find(x => x.OrderId == paymentPlanData.OrderId && x.SubOrderId == paymentPlanData.SubOrderId);
                            if (match != null)
                            {
                                paymentPlanData.DppId = match.DppId;
                                PaymentContext.CMSPaymentPlanUpdate(paymentPlanData.PaymentPlanId, paymentPlanData.OperId, paymentPlanData.DppId);
                            }
                        }

                        //remove cache
                        CacheBase.Remove<PaymentPlanCreate>(key);

                        //callback to DOP
                        object data = new
                        {
                            order_id = orderId,
                            account_number = accountNumber,
                            status = "Success",
                            status_code = "00",
                        };

                        DOPTTCallbackRequest request = new DOPTTCallbackRequest
                        {
                            Router = "/callback/payment/create",
                            Data = FunctionBase.Serialize(data)
                        };

                        DopTTCallback(requestId, request);
                    }
                }

                //update cache
                if (result == false)
                {
                    planCache.PaymentPlanData = paymentPlanDatas;
                    planCache.TimesRetry = isNew ? DefaultRetryCount : timesRetry;
                    planCache.StrExecuteAt = FormatNextAttempt(ComputeBackOff(planCache.TimesRetry));
                    planCache.RequestId = requestId;
                    planCache.Key = key;
                    CacheBase.Update(key, planCache);
                }

                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool CMSPaymentPlanCancel(string requestId, PaymentPlanRequest requestData, out string responseMessage, out string responseCode)
        {
            responseMessage = responseCode = string.Empty;
            try
            {
                if (PaymentContext.CMSPaymentPlanQuery(requestData, out List<PaymentPlanData> paymentPlanDatas) == false)
                {
                    responseCode = ResponseEnum.NotFound;
                    responseMessage = "";
                    return false;
                }

                if (requestData.OrderInfo.Any(o => FunctionBase.IsNullOrWhiteSpace(o.DppId)))
                {
                    responseMessage = string.Format(
                        ServiceGateway.Model.Enum.ResourceEnum.InvalidData,
                        $"DppId:{null}");
                    return false;
                }

                if (requestData.OrderInfo.Any(o => o.Amount == 0) || InValidOrderAmount(paymentPlanDatas, requestData.OrderInfo))
                {
                    responseCode = InstalmentCodeEnum.InvalidAmountTerms;
                    responseMessage = string.Format(InstalmentCodeEnum.GetDescription(responseCode), "Amount");
                    return false;
                }

                List<string> missingDppId = requestData.OrderInfo.Select(a => a.DppId).Except(
                    paymentPlanDatas.Select(d => d.DppId)).ToList();

                if (missingDppId.Any())
                {
                    responseCode = ResponseEnum.NotFound;
                    foreach (string dppId in missingDppId)
                    {
                        responseMessage += string.Format(
                            ServiceGateway.Model.Enum.ResourceEnum.InvalidData,
                            $"DppId:{dppId}");
                    }

                    return false;
                }

                Dictionary<string, long> planByDppId = paymentPlanDatas
                    .ToDictionary(x => x.DppId, x => x.PaymentPlanId);

                List<PaymentPlanRefundData> matchedDppId = requestData.OrderInfo
                    .Where(o => planByDppId.ContainsKey(o.DppId))
                    .Select(o => new PaymentPlanRefundData
                    {
                        PaymentPlanId = planByDppId[o.DppId],
                        AccountNumber = requestData.AccountNumber,
                        Amount = o.Amount,
                        OrderId = requestData.OrderId,
                        SubOrderId = o.SubOrderId,
                        RequestId = requestData.RequestId,
                        DppId = o.DppId
                    })
                    .ToList();

                List<PaymentPlanRefundData> paymentPlanRefundDatas;
                string key = $"{requestData.AccountNumber}-{requestData.RequestId}";

                // Retry flow
                if (requestData.IsRetry)
                {
                    PaymentPlanRefund paymentPlanRefund = CacheBase.Receive<PaymentPlanRefund>(key);
                    if (paymentPlanRefund != null && paymentPlanRefund.PaymentPlanRefundData.Any())
                    {
                        paymentPlanRefundDatas = paymentPlanRefund.PaymentPlanRefundData;
                    }
                    else
                    {
                        PaymentContext.CMSPaymentPlanRefundQuery(requestData, out paymentPlanRefundDatas);
                    }

                    WithKeyGate(key, () => CMSPaymentPlanCancelDPP(requestId, paymentPlanRefundDatas, key: key));

                    return true;
                }

                // New flow
                if (PaymentContext.CMSPaymentPlanRefundQuery(requestData, out paymentPlanRefundDatas))
                {
                    responseCode = InstalmentCodeEnum.DupRequestId;
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return false;
                }

                if (PaymentContext.CMSPaymentPlanRefundCreate(matchedDppId, out responseMessage) == false)
                {
                    return false;
                }

                FireAndForgetKeyed(key, () => CMSPaymentPlanCancelDPP(requestId, matchedDppId));

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool CMSPaymentPlanCancelDPP(string requestId, List<PaymentPlanRefundData> paymentPlanRefundDatas, byte timesRetry = 0, string key = null)
        {
            try
            {
                string accountNumber = paymentPlanRefundDatas[0].AccountNumber;
                string orderId = paymentPlanRefundDatas[0].OrderId;
                string requestRefundId = paymentPlanRefundDatas[0].RequestId;
                bool isNew = string.IsNullOrWhiteSpace(key);
                PaymentPlanRefund planCache = new PaymentPlanRefund();

                if (isNew)
                {
                    key = $"{accountNumber}-{requestRefundId}";
                    planCache.PaymentPlanRefundData = paymentPlanRefundDatas;
                    CacheBase.Insert(key, planCache);
                }

                foreach (PaymentPlanRefundData plan in paymentPlanRefundDatas)
                {
                    if (ProcessCancel(requestId, plan) && CustomerContext.GetDppInfo(requestId, plan.DppId, out DppInfo dppInfo))
                    {
                        ProcessCdaTran(requestId, plan, dppInfo);
                        ProcessRepayment(requestId, plan, dppInfo);
                        ProcessDppNew(requestId, plan, dppInfo);
                    }
                }

                // Nếu tất cả đã cancel + CDA + repayment => callback DOP
                if (paymentPlanRefundDatas.All(p => p.IsRefund && p.IsCDA && p.IsRepayment && p.IsDppNew))
                {
                    CacheBase.Remove<PaymentPlanRefund>(key);
                    SendDopCallback(requestId, requestRefundId, accountNumber, orderId, paymentPlanRefundDatas);
                    return true;
                }

                // update lại cache
                planCache.PaymentPlanRefundData = paymentPlanRefundDatas;
                planCache.TimesRetry = isNew ? DefaultRetryCount : timesRetry;
                planCache.StrExecuteAt = FormatNextAttempt(ComputeBackOff(planCache.TimesRetry));
                planCache.RequestId = requestId;
                planCache.Key = key;
                CacheBase.Update(key, planCache);

                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static bool ProcessCancel(string requestId, PaymentPlanRefundData plan)
        {
            string operId = string.Empty;
            bool result = false;

            if (plan.IsRefund)
            {
                result = true;
            }

            OperationRequest request = new OperationRequest
            {
                AccountNumber = plan.AccountNumber,
                Amount = plan.Amount,
                NetworkRefnum = plan.DppId,
                Type = OperationTypeEnum.DPP_PURCHASE_REFUND
            };

            if (result || new CMSSoapService(requestId).OperationRequest(request, out operId))
            {
                PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId);
                plan.IsRefund = true;
                plan.OperId = operId;
                return true;
            }

            return false;
        }

        private static bool ProcessCdaTran(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo)
        {
            if (plan.IsCDA) return true;

            Debt debtCda = dppInfo.Actions.FirstOrDefault(d => d.Action == ActionEnum.CDA);

            if (debtCda == null || debtCda.Amount <= 0)
            {
                bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, plan.OperId, nameof(plan.IsCDA));
                if (up) plan.IsCDA = true;
                return up;
            }

            OperationRequest req = new OperationRequest
            {
                AccountNumber = plan.AccountNumber,
                Amount = debtCda.Amount,
                OriginatorRefnum = debtCda.DebtId,
                Type = OperationTypeEnum.CDA_TRAN
            };

            return SendOperation(requestId, plan, req, nameof(plan.IsCDA), val => plan.IsCDA = val);
        }

        private static bool ProcessRepayment(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo)
        {
            if (plan.IsRepayment) return true;
            //*/
            string operId = string.Empty;
            bool allOk = true;
            foreach (Debt debt in dppInfo.Actions.Where(d => d.Action == ActionEnum.RePayment))
            {
                OperationRequest req = new OperationRequest
                {
                    AccountNumber = plan.AccountNumber,
                    Amount = debt.Amount,
                    OriginatorRefnum = debt.DebtId,
                    OperType = Enum.ResourceEnum.RefundRepayment,
                    Type = debt.Amount > 0 ? OperationTypeEnum.REPAYMENT : OperationTypeEnum.ZERO_REPAYMENT
                };

                // chỉ trả True khi tất cả là true
                allOk &= new CMSSoapService(requestId).OperationRequest(req, out operId);
            }

            if (!allOk) return false;

            bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId, nameof(plan.IsRepayment));
            if (up) plan.IsRepayment = true;
            return up;
        }

        private static bool ProcessDppNew(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo)
        {
            if (plan.IsDppNew) return true;

            Debt debtDppNew = dppInfo.Actions.FirstOrDefault(d => d.Action == ActionEnum.DppNew);

            if (debtDppNew == null || debtDppNew.Amount <= 0)
            {
                bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, plan.OperId, nameof(plan.IsDppNew));

                if (up)
                {
                    plan.IsDppNew = true;
                    plan.OperId = string.Empty;
                }

                return up;
            }

            OperationRequest req = new OperationRequest
            {
                AccountNumber = plan.AccountNumber,
                Amount = debtDppNew.Amount,
                OriginatorRefnum = plan.SubOrderId,
                NetworkRefnum = plan.RequestId,
                OperCount = debtDppNew.Tenor,
                Type = OperationTypeEnum.DPP_PURCHASE
            };

            plan.Tenor = debtDppNew.Tenor;

            if (SendOperation(requestId, plan, req, nameof(plan.IsDppNew), val => plan.IsDppNew = val))
            {
                CustomerContext.GetDppId(requestId, plan.OperId, out string dppId);
                PaymentContext.CMSPaymentPlanUpdate(plan.PaymentPlanId, plan.OperId, property: nameof(plan.IsRefund));
                return PaymentContext.CMSPaymentPlanCreate(new PaymentPlanRequest
                {
                    AccountNumber = plan.AccountNumber,
                    OrderId = plan.OrderId,
                    IsDpp = true,
                    OrderInfo = new List<Order> { new Order { Amount = debtDppNew.Amount, SubOrderId = plan.SubOrderId, Tenor = debtDppNew.Tenor, DppId = dppId } }
                }, out _, out _);
            }

            return true;
        }

        private static bool SendOperation(
            string requestId,
            PaymentPlanRefundData plan,
            OperationRequest req,
            string property,
            Action<bool> markFlag)
        {
            if (new CMSSoapService(requestId).OperationRequest(req, out string operId))
            {
                plan.OperId = operId;
                bool ok = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId, property: property);
                if (ok) markFlag(true);
                return ok;
            }

            return false;
        }

        private static void SendDopCallback(string requestId, string refundRequestId, string accountNumber, string orderId, List<PaymentPlanRefundData> plans)
        {
            object data = new
            {
                AccountNumber = accountNumber,
                OrderId = orderId,
                RequestId = refundRequestId,
                OrderInfo = plans.Select(s => new { s.SubOrderId, s.Amount, s.Tenor, s.OperId }).ToList(),
                ResultCode = "0"
            };

            DOPTTCallbackRequest request = new DOPTTCallbackRequest
            {
                Router = "/callback/payment/refund",
                Data = FunctionBase.Serialize(data)
            };

            DopTTCallback(requestId, request);
        }


        private static bool IsDuplicateSubOrderId(List<Order> orderInfoList, out string code)
        {
            code = string.Empty;

            if (orderInfoList == null || !orderInfoList.Any())
            {
                code = InstalmentCodeEnum.InvalidObject;
                return true;
            }

            List<string> subOrderIds = orderInfoList.Select(x => x.SubOrderId).ToList();

            List<string> duplicates = subOrderIds
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicates.Any())
            {
                code = InstalmentCodeEnum.DupSubOrderId;
                return true;
            }

            return false;
        }

        private static bool InValidOrderAmount(
            List<PaymentPlanData> plans,
            List<Order> orders)
        {
            Dictionary<string, int> planByDpp = plans
                .ToDictionary(p => p.DppId, p => p.Amount, StringComparer.Ordinal);

            foreach (Order o in orders)
            {
                if (planByDpp.TryGetValue(o.DppId, out int planAmount))
                {
                    if (o.Amount > planAmount) return true;
                }
            }

            return false;
        }


        private static bool DopTTCallback(string requestId, object data)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestId;
            requestInfo.Function = FunctionAPIEnum.DOPTTCallback;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}
