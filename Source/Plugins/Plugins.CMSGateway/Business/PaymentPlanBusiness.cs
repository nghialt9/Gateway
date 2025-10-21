using System;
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
        private const int MaxParallel = 50;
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

        private static void WithKeyGate(string key, Action work)
        {
            var lockId = $"pp:{key}";
            if (RedisDistributedLock.TryAcquire(lockId, out var token))
            {
                try
                {
                    work();
                }
                finally
                {
                    RedisDistributedLock.Release(lockId, token);
                }
            }
            else
            {
                LogController.LogInfo($"Skip {key} because distributed lock is held.");
            }

        }

        private static void FireAndForgetKeyed(string key, Action action)
        {
            _ = Task.Run(async () =>
            {
                string token = null;
                string lockId = $"pp:{key}";
                try
                {
                    // 1) GIỚI HẠN SONG SONG TRƯỚC
                    await WorkerGate.WaitAsync().ConfigureAwait(false);
                    try
                    {
                        // 2) SAU KHI CÓ SLOT, MỚI THỬ LẤY LOCK (giảm thời gian “đốt TTL”)
                        if (!RedisDistributedLock.TryAcquire(lockId, out token))
                        {
                            LogController.LogInfo($"Skip {key} because distributed lock is held.");
                            return;
                        }

                        // 3) CHẠY ACTION
                        action();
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
                    if (!string.IsNullOrEmpty(token))
                        RedisDistributedLock.Release(lockId, token);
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

                    if(paymentPlanDatas.Count == 0)
                    {
                        responseCode = ResponseEnum.NotFound;
                        return false;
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

                FireAndForgetKeyed(key, () => CMSPaymentPlanCreateDPP(requestId, paymentPlanDatas));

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
            bool result, isSucess = false;
            bool isNew = FunctionBase.IsNullOrWhiteSpace(key);
            string accountNumber = paymentPlanDatas[0].AccountNumber,
                orderId = paymentPlanDatas[0].OrderId,
                message = string.Empty;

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
                    if (CustomerContext.IsPayment(requestId, paymentPlanData.OrderId, paymentPlanData.SubOrderId, out message))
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
                        message = request.Message;
                    }

                    if (result)
                    {
                        PaymentContext.CMSPaymentPlanUpdate(paymentPlanData.PaymentPlanId, operId, out message);
                        paymentPlanData.IsDpp = true;
                        paymentPlanData.OperId = operId;
                    }
                }

                result = paymentPlanDatas.All(p => p.IsDpp);

                if (result)
                {
                    result = CustomerContext.UpdatePaymentPlanDPP(requestId, orderId, accountNumber,
                        out List<PaymentPlanData> planDatas, out message);
                    if (result)
                    {
                        //Update DPPID 
                        foreach (PaymentPlanData paymentPlanData in paymentPlanDatas.Where(p =>
                            FunctionBase.IsNullOrWhiteSpace(p.DppId)))
                        {
                            PaymentPlanData match = planDatas.Find(x =>
                                x.OrderId == paymentPlanData.OrderId && x.SubOrderId == paymentPlanData.SubOrderId);
                            if (match != null)
                            {
                                paymentPlanData.DppId = match.DppId;
                                PaymentContext.CMSPaymentPlanUpdate(paymentPlanData.PaymentPlanId,
                                    paymentPlanData.OperId, out message, paymentPlanData.DppId);
                            }
                        }

                        isSucess = true;
                        //remove cache
                        CacheBase.Remove<PaymentPlanCreate>(key);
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
                message = $"{ex.Message} {ex.InnerException?.Message}";
                return false;
            }
            finally
            {
                //callback to DOP
                object data = new
                {
                    order_id = orderId,
                    account_number = accountNumber,
                    status = isSucess ? "Success" : "Pending",
                    status_code = isSucess ? "00" : "01",
                    message
                };

                DOPTTCallbackRequest request = new DOPTTCallbackRequest
                {
                    Router = "/callback/payment/create",
                    Data = FunctionBase.Serialize(data)
                };

                DopTTCallback(requestId, request);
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

                //if (requestData.OrderInfo.Any(o => o.Amount == 0) || InValidOrderAmount(paymentPlanDatas, requestData.OrderInfo))
                if (requestData.OrderInfo.Any(o => o.Amount == 0))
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

                    if (paymentPlanRefundDatas.Count == 0)
                    {
                        responseCode = ResponseEnum.NotFound;
                        return false;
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
            string accountNumber = paymentPlanRefundDatas[0].AccountNumber;
            string orderId = paymentPlanRefundDatas[0].OrderId;
            string requestRefundId = paymentPlanRefundDatas[0].RequestId;
            bool isNew = string.IsNullOrWhiteSpace(key), isSucess = false;
            string message = string.Empty;
            PaymentPlanRefund planCache = new PaymentPlanRefund();

            try
            {
                if (isNew)
                {
                    key = $"{accountNumber}-{requestRefundId}";
                    planCache.PaymentPlanRefundData = paymentPlanRefundDatas;
                    CacheBase.Insert(key, planCache);
                }

                foreach (PaymentPlanRefundData plan in paymentPlanRefundDatas)
                {
                    DppInfo dppInfo;
                    bool ok =
                        ProcessCancel(requestId, plan, out message) &&
                        CustomerContext.GetDppInfo(requestId, plan, out dppInfo, out message) &&
                        ProcessCdaTran(requestId, plan, dppInfo, out message) &&
                        ProcessRepayment(requestId, plan, dppInfo, out message) &&
                        ProcessDppNew(requestId, plan, dppInfo, out message);
                }

                // Nếu tất cả đã cancel + CDA + repayment => callback DOP
                if (paymentPlanRefundDatas.All(p => p.IsRefund && p.IsCDA && p.IsRepayment && p.IsDppNew))
                {
                    CacheBase.Remove<PaymentPlanRefund>(key);
                    isSucess = true;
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
                message = $"{ex.Message} {ex.InnerException?.Message}";
                LogController.LogError(ex);
                return false;
            }
            finally
            {
                SendDopCallback(requestId, requestRefundId, accountNumber, orderId, paymentPlanRefundDatas, message, isSucess);
            }
        }

        private static bool ProcessCancel(string requestId, PaymentPlanRefundData plan, out string message)
        {
            string operId = message = string.Empty;
            if (plan.IsRefund)
            {
                return true;
            }

            bool result;
            if (CustomerContext.IsReFund(requestId, plan.DppId, out message))
            {
                result = true;
            }
            else
            {
                OperationRequest request = new OperationRequest
                {
                    AccountNumber = plan.AccountNumber,
                    Amount = plan.Amount,
                    NetworkRefnum = plan.DppId,
                    Type = OperationTypeEnum.DPP_PURCHASE_REFUND
                };

                result = new CMSSoapService(requestId).OperationRequest(request, out operId);
                message = request.Message;
            }

            if (result)
            {
                PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId, out message);
                plan.IsRefund = true;
                plan.OperId = operId;
                return true;
            }

            return false;
        }

        private static bool ProcessCdaTran(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo, out string message)
        {
            message = string.Empty;
            if (plan.IsCDA) return true;

            Debt debtCda = dppInfo.Actions.FirstOrDefault(d => d.Action == ActionEnum.CDA);

            if (debtCda == null || debtCda.Amount <= 0 || CustomerContext.IsCDA(requestId, debtCda.DebtId, out message))
            {
                bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, plan.OperId, out message, nameof(plan.IsCDA));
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

            return SendOperation(requestId, plan, req, nameof(plan.IsCDA), val => plan.IsCDA = val, out message);
        }

        private static bool ProcessRepayment(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo, out string message)
        {
            message = string.Empty;
            if (plan.IsRepayment) return true;

            string operId = string.Empty;
            bool allOk = true;
            int i = 0;
            foreach (Debt debt in dppInfo.Actions.Where(d => d.Action == ActionEnum.RePayment))
            {
                string id = debt.DebtId == "0" ? plan.DppId : debt.DebtId;
                string netRef = $"901{id}{debt.Amount}{i}";
                if (CustomerContext.IsRePayment(requestId, debt.DebtId, netRef, out message))
                {
                    continue;
                }

                OperationRequest req = new OperationRequest
                {
                    AccountNumber = plan.AccountNumber,
                    Amount = debt.Amount,
                    OriginatorRefnum = debt.DebtId,
                    NetworkRefnum = netRef,
                    OperType = Enum.ResourceEnum.RefundRepayment,
                    Type = debt.Amount > 0 ? OperationTypeEnum.REPAYMENT : OperationTypeEnum.ZERO_REPAYMENT
                };

                // chỉ trả True khi tất cả là true
                allOk &= new CMSSoapService(requestId).OperationRequest(req, out operId);
                message = FunctionBase.IsNullOrWhiteSpace(req.Message) ? message : req.Message;
            }

            if (!allOk) return false;

            bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId, out message, nameof(plan.IsRepayment));
            if (up) plan.IsRepayment = true;
            return up;
        }

        private static bool ProcessDppNew(string requestId, PaymentPlanRefundData plan, DppInfo dppInfo, out string message)
        {
            message = string.Empty;
            if (plan.IsDppNew) return true;

            Debt debtDppNew = dppInfo.Actions.FirstOrDefault(d => d.Action == ActionEnum.DppNew);

            if (debtDppNew == null || debtDppNew.Amount <= 0 || CustomerContext.IsPayment(requestId, plan.RequestId, plan.SubOrderId, out message))
            {
                bool up = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, plan.OperId, out message, nameof(plan.IsDppNew));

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

            if (SendOperation(requestId, plan, req, nameof(plan.IsDppNew), val => plan.IsDppNew = val, out message))
            {
                CustomerContext.GetDppId(requestId, plan.OperId, out string dppId, out message);
                PaymentContext.CMSPaymentPlanUpdate(plan.PaymentPlanId, plan.OperId, out message, property: nameof(plan.IsRefund));
                return PaymentContext.CMSPaymentPlanCreate(new PaymentPlanRequest
                {
                    AccountNumber = plan.AccountNumber,
                    OrderId = plan.OrderId,
                    IsDpp = true,
                    OrderInfo = new List<Order> { new Order { Amount = debtDppNew.Amount, SubOrderId = plan.SubOrderId, Tenor = debtDppNew.Tenor, DppId = dppId } }
                }, out _, out message);
            }

            return true;
        }

        private static bool SendOperation(
            string requestId,
            PaymentPlanRefundData plan,
            OperationRequest req,
            string property,
            Action<bool> markFlag,
            out string message)
        {
            if (new CMSSoapService(requestId).OperationRequest(req, out string operId))
            {
                plan.OperId = operId;
                bool ok = PaymentContext.CMSPaymentPlanRefundUpdate(plan.PaymentPlanRefundId, operId, out message, property: property);
                if (ok) markFlag(true);
                return ok;
            }

            message = req.Message;
            return false;
        }

        private static void SendDopCallback(
            string requestId, 
            string refundRequestId, 
            string accountNumber, 
            string orderId,
            List<PaymentPlanRefundData> plans,
            string message,
            bool isSucess)
        {
            object data = new
            {
                AccountNumber = accountNumber,
                OrderId = orderId,
                RequestId = refundRequestId,
                OrderInfo = plans?.Select(s => new { s.SubOrderId, s.Amount, s.Tenor, s.OperId }).ToList(),
                ResultCode = isSucess ? "00" : "01",
                Message = message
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
