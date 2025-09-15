using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Models.DebtConversion;
using Plugins.PaymentGateway.Models.Disbursement;
using Plugins.PaymentGateway.Providers;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Plugins.PaymentGateway.Services
{
    public class DebtConversionService : MasterService
    {
        public static DebtConversionConfig Config { get; set; }
        private static readonly Semaphore SemaphoreDebtConversion = new Semaphore(5, 5, FunctionBase.GetGUID());

        public DebtConversionService(string requestID) : base(requestID)
        {
            if (Config == null)
            {
                Config = CacheBase.Receive<DebtConversionConfig>(CacheKeyNameEnum.DebtConversionConfig);
            }
        }

        #region UTILS

        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            Thread thread = new Thread(() =>
            {
                try
                {
                    threadStart();
                }
                finally { semaphore.Release(); }
            });
            return thread;
        }

        public static IEnumerable<List<T>> Batches<T>(List<T> source, int length)
        {
            if (length <= 0)
                throw new ArgumentException("length = " + length);

            int size = source.Count;
            if (size <= 0)
                yield return new List<T>();

            int fullChunks = (size - 1) / length;

            for (int i = 0; i <= fullChunks; i++)
            {
                yield return source.GetRange(i * length, i == fullChunks ? size - i * length : length);
            }
        }

        #endregion

        public bool ConvertPrincipalDebt(DebtConversionRequest request, out string description)
        {
            description = string.Empty;
            Dictionary<string, AccountInfo> accountDict = new Dictionary<string, AccountInfo>();
            List<DebtConversionData> datas;

            bool isReError = DebtConversionTypeEnum.ReError == request.Type;
            if (DebtConversionTypeEnum.Retry == request.Type)
            {
                datas = DebtConversionContext.GetListDebtConversionByStatus(request.Ids, DebtConversionStatusEnum.APPROVED, true);
            }
            else
            {
                datas = DebtConversionContext.GetListDebtConversionByStatus(request.Ids, DebtConversionStatusEnum.APPROVED);
            }

            if (!datas.Any())
            {
                description = isReError ? "Dữ liệu đang được xử lí" : "Dữ liệu không tìm thấy";
                LogController.LogTrace(RequestID, $"Type {request.Type} query Data is not found with Ids: {string.Join(",", request.Ids)}");
                return false;
            }

            if (DebtConversionTypeEnum.Conversion == request.Type && !CheckAccountInfo(datas, out accountDict).Any())
            {
                LogController.LogTrace(RequestID, "Account is not found with Ids: " + string.Join(",", request.Ids));
                description = "Dữ liệu không hợp lệ";
                return false;
            }

            foreach (DebtConversionData data in datas)
            {
                if (Config.ProcessingAccount.TryGetValue(data.Id, out string value) &&
                    data.AccountNumber == value)
                {
                    LogController.LogTrace(RequestID, $"AccountNumber {data.AccountNumber} is processing...");
                    continue;
                }

                Config.ProcessingAccount.Add(data.Id, data.AccountNumber);

                if (DebtConversionTypeEnum.Conversion == request.Type)
                {
                    data.TerminalId = Config.TerminalId;
                    data.MerchantId = Config.MerchantId;
                    data.ProductId = Config.ProductId;
                }

                Thread thread = SpawnThread(
                    SemaphoreDebtConversion,
                    () =>
                    {
                        ProcessConversion(FunctionBase.GetGUID(), data, accountDict, request.Type);
                    });
                thread.Start();
            }
            return true;
        }

        public void ProcessConversion(string requestId, DebtConversionData data, Dictionary<string, AccountInfo> accountDict, DebtConversionTypeEnum type)
        {
            LogController.LogTrace(requestId, $"MasterId {RequestID} process convert accountNumber {data.AccountNumber} with type {type} ");
            DebtConversionProcessData processData = new DebtConversionProcessData();
            DebtConversionEnum process = DebtConversionEnum.CHANGE_ACCOUNT_STATUS;
            bool isDone = false;
            bool isRetry = DebtConversionTypeEnum.Retry == type;
            bool isReError = DebtConversionTypeEnum.ReError == type;
            try
            {
                if (!GetDataInfo(requestId, data, accountDict, type, out processData) || processData.AccountInfo == null)
                {
                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} GetDataInfo is failed.");
                    UpdateProcessStatus(data, DebtConversionEnum.CHECK_ACCOUNT_INFO, DebtConversionProcessStatusEnum.FAILED);
                    return;
                }

                if (processData.ProcessName.HasValue)
                {
                    process = processData.ProcessName.Value;
                }

                var remainProcessArray = Config.ProcessArray.SkipWhile(p => process != p);
                foreach (var processEnum in remainProcessArray)
                {
                    bool isPassed = false;
                    bool isTimeout = false;
                    bool queryCard = true;
                    process = processEnum;

                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} in process {process} with ReError = {isReError}, Retry = {isRetry}");

                    switch (process)
                    {
                        case DebtConversionEnum.CHANGE_ACCOUNT_STATUS:
                            if (isReError || isRetry)
                            {
                                if (string.IsNullOrEmpty(data.AccountStatusAfter) || AccountStatusEnum.ACSTTRAN.ToString() != data.AccountStatusAfter)
                                {
                                    CardData cardData = QueryCard(requestId, data.AccountNumber);
                                    if (cardData == null)
                                    {
                                        CacheBase.Remove<DebtConversionProcessData>(data.AccountNumber);
                                        UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                        return;
                                    }

                                    if (AccountStatusEnum.ACSTTRAN.ToString() == cardData.AccountStatus)
                                    {
                                        data.AccountStatusAfter = cardData.AccountStatus;
                                        isPassed = true;
                                        break;
                                    }
                                }

                                // Check Account Info again
                                if (GetAccountInfo(new List<string> { data.AccountNumber }, out AccountInfoData accountInfoData))
                                {
                                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is not found.");
                                    CacheBase.Remove<DebtConversionProcessData>(data.AccountNumber);
                                    UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                    return;
                                }

                                processData.AccountInfo = accountInfoData.Data[0];

                                // Build params
                                Dictionary<string, AccountInfo> dict = new Dictionary<string, AccountInfo>()
                                {
                                    { data.AccountNumber, processData.AccountInfo },
                                };
                                List<DebtConversionData> list = new List<DebtConversionData>() { data };

                                // BIND DATA INFO
                                List<DebtConversionData> finalData = BindDataInfo(requestId, list, dict);
                                if (!finalData.Any())
                                {
                                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is invalid.");
                                    CacheBase.Remove<DebtConversionProcessData>(data.AccountNumber);
                                    UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.INVALID);
                                    return;
                                }

                                data = finalData[0];
                            }

                            isPassed = DoCallFunction(requestId, () => ChangeAccount(requestId, process, data), process, data.AccountNumber, out isTimeout);
                            break;

                        case DebtConversionEnum.ISSUING_FASMO:
                            if (isReError || isRetry)
                            {
                                if (!string.IsNullOrEmpty(data.AccountFasmoNumber))
                                {
                                    isPassed = true;
                                    break;
                                }

                                // Check Account Fasmo
                                CheckExistsAppData checkExistsAppData = ODSContext.CheckExistsApp($"{data.ApplicationNumber}_{Config.CardType}");
                                if (checkExistsAppData == null)
                                {
                                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is ReError = {isReError} or isRetry = {isRetry} cannot check exists data.");
                                    UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                    return;
                                }

                                if (!string.IsNullOrEmpty(checkExistsAppData.AccountNumber) && checkExistsAppData.IsOnCms)
                                {
                                    data.AccountFasmoNumber = checkExistsAppData.AccountNumber;
                                    isPassed = true;
                                    break;
                                }
                            }

                            isPassed = DoCallFunction(requestId, () => IssuingFasmo(requestId, data, processData.AccountInfo), process, data.AccountNumber, out isTimeout);
                            break;

                        case DebtConversionEnum.FASMO_DISBURSEMENT_CLEARING:
                            if (isReError || isRetry)
                            {
                                if (GetAccountInfo(new List<string> { data.AccountFasmoNumber }, out AccountInfoData accountInfoData))
                                {
                                    LogController.LogTrace(requestId, $"AccountFasmoNumber  {data.AccountFasmoNumber} is not found.");
                                    UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                    return;
                                }

                                processData.AccountInfo = accountInfoData.Data[0];
                                LogController.LogTrace(requestId, $"AccountFasmoNumber {data.AccountFasmoNumber} has DppHolding {processData.AccountInfo.DppHolding}.");

                                if (processData.AccountInfo.DppHolding != 0)
                                {
                                    isPassed = true;
                                    break;
                                }
                            }

                            isPassed = DoCallFunction(requestId, () => ChangeAccount(requestId, process, data), process, data.AccountNumber, out isTimeout);
                            break;

                        case DebtConversionEnum.CREDIT_ADJUSTMENT:
                            if (isReError || isRetry)
                            {
                                if (data.OverDraftAmountAfter == 0)
                                {
                                    isDone = true;
                                    break;
                                }

                                Thread.Sleep(TimeSpan.FromSeconds(Config.SleepODSSecond));

                                CardData cardData = QueryCard(requestId, data.AccountNumber);
                                if (cardData == null)
                                {
                                    UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                    return;
                                }

                                if (cardData.OverdrafAmount == 0)
                                {
                                    data.AccountStatusAfter = cardData.AccountStatus;
                                    data.OverDraftAmountAfter = cardData.OverdrafAmount;
                                    queryCard = false;
                                    isDone = true;
                                    break;
                                }
                            }

                            isDone = DoCallFunction(requestId, () => ChangeAccount(requestId, process, data), process, data.AccountNumber, out isTimeout);
                            break;

                        default:
                            LogController.LogTrace(requestId, "Process invalid = " + process);
                            return;
                    }

                    // end process
                    if (isDone)
                    {
                        LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} convert successfully..");

                        if (queryCard)
                        {
                            Thread.Sleep(TimeSpan.FromSeconds(Config.SleepODSSecond));

                            // get info after done
                            CardData cardData = QueryCard(requestId, data.AccountNumber);
                            if (cardData == null)
                            {
                                UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                                return;
                            }

                            data.AccountStatusAfter = cardData.AccountStatus;
                            data.OverDraftAmountAfter = cardData.OverdrafAmount;
                        }

                        UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.DONE);
                        if (isReError || isRetry)
                        {
                            CacheBase.Remove<DebtConversionProcessData>(data.AccountNumber);
                        }

                        return;
                    }

                    // sleep time in proccesses
                    Thread.Sleep(TimeSpan.FromSeconds(Config.SleepFuncSecond));

                    if (!isPassed)
                    {
                        LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is timeout = {isTimeout} or Retry = {isRetry} or ReError = {isReError} NOT PASSED in process {process}....");

                        // issuing_fasmo is failed => get account_status to update
                        if (DebtConversionEnum.ISSUING_FASMO == process)
                        {
                            Thread.Sleep(TimeSpan.FromSeconds(Config.SleepODSSecond));
                            CardData cardData = QueryCard(requestId, data.AccountNumber);
                            if (cardData != null)
                            {
                                data.AccountStatusAfter = cardData.AccountStatus;
                            }
                        }

                        // caching
                        processData.Id = data.Id;
                        processData.ProcessName = process;
                        processData.ProcessStatus = DebtConversionProcessStatusEnum.FAILED;
                        processData.ExecuteAt = DateTime.Now.AddMinutes(Config.MinutesCycleSchedule);

                        // re-error or timeout api => update failed
                        if (isReError || isTimeout)
                        {
                            LogController.LogTrace(requestId, $"Case ReError = {isReError} or Timeout = {isTimeout} update failed..");
                            processData.Type = isTimeout ? DebtConversionTypeEnum.Timeout : DebtConversionTypeEnum.ReError;
                            processData.RetryTime = -1;
                            CacheBase.Update(data.AccountNumber, processData);
                            UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                            return;
                        }

                        // if retry done => update to re-error
                        if (isRetry && processData.RetryTime == 0)
                        {
                            LogController.LogTrace(requestId, $"Case Retry = {isRetry} with RetryTime = 0");
                            // retry => timeout => change to timeout and retry 3times
                            processData.RetryTime = -1;
                            processData.Type = DebtConversionTypeEnum.ReError;
                            CacheBase.Update(data.AccountNumber, processData);
                            UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
                            return;
                        }

                        // not re-error => decrease retry
                        if (isRetry && processData.RetryTime > 0)
                        {
                            LogController.LogTrace(requestId, $"Case Retry = {isRetry} with RetryTime = {processData.RetryTime}");
                            processData.RetryTime--;
                            CacheBase.Update(data.AccountNumber, processData);
                            UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED, true);
                            return;
                        }

                        LogController.LogTrace(requestId, $"Insert Cache with process {process} waiting for retry...");
                        // not re-error => retry 
                        processData.Type = DebtConversionTypeEnum.Retry;
                        processData.RetryTime = Config.RetryTime;
                        CacheBase.Insert(data.AccountNumber, processData);
                        UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED, true);
                        return;
                    }

                    // passed
                    if (isPassed)
                    {
                        LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is PASSED with process {process} with Retry = {isRetry} or ReError = {isReError}");
                        if (isRetry)
                        {
                            processData.RetryTime = -1; // reset time
                        }
                        UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.PASSED);
                    }
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestId, "Error ProcessConversion throws: " + ex);
                processData.Id = data.Id;
                processData.ProcessName = process;
                processData.Type = DebtConversionTypeEnum.ReError;
                processData.ProcessStatus = DebtConversionProcessStatusEnum.FAILED;
                processData.RetryTime = -1;
                CacheBase.Update(data.AccountNumber, processData);
                UpdateProcessStatus(data, process, DebtConversionProcessStatusEnum.FAILED);
            }
            finally
            {
                Config.ProcessingAccount.Remove(data.Id);
            }
        }

        #region PROCESS

        private bool DoCallFunction(string requestId, Func<bool> function, DebtConversionEnum process, string accountNumber, out bool isTimeout)
        {
            isTimeout = false;

            var task = Task.Run(function);
            if (!task.Wait(TimeSpan.FromMilliseconds(Timeout)))
            {
                LogController.LogTrace(requestId, $"Error AccountNumber {accountNumber} in {process} is timed out...");
                isTimeout = true;
                return false;
            }

            bool result = task.Result;
            if (!result)
            {
                LogController.LogTrace(requestId, $"AccountNumber {accountNumber} do {process} with result {result}...");
            }

            return result;
        }

        private List<DebtConversionData> CheckAccountInfo(List<DebtConversionData> datas, out Dictionary<string, AccountInfo> accountDict)
        {
            accountDict = new Dictionary<string, AccountInfo>();

            List<string> accountNumbers = datas.Select(item => item.AccountNumber).ToList();
            var batchAccountNumber = Batches(accountNumbers, 50);

            foreach (List<string> list in batchAccountNumber)
            {

                if (GetAccountInfo(accountNumbers, out AccountInfoData accountInfoData))
                {
                    LogController.LogTrace(RequestID, "AccountNumbers is not found.");
                    return new List<DebtConversionData>();
                }

                foreach (AccountInfo info in accountInfoData.Data)
                {
                    if (accountDict.ContainsKey(info.AccountNumber))
                    {
                        LogController.LogTrace(RequestID, $"AccountNumber {info.AccountNumber} exists in Dict.");
                        continue;
                    }
                    else
                    {
                        accountDict.Add(info.AccountNumber, info);
                    }
                }
            }

            return BindDataInfo(RequestID, datas, accountDict);
        }

        private bool GetAccountInfo(List<string> accountNumbers, out AccountInfoData accountInfoData)
        {
            accountInfoData = ODSContext.GetAccountInfo(accountNumbers, "acc_and_card_customer_info");
            return accountInfoData == null || accountInfoData.Data == null || !accountInfoData.Data.Any();
        }

        private bool GetDataInfo(string requestId, DebtConversionData data, Dictionary<string, AccountInfo> accountDict, DebtConversionTypeEnum type,
                                out DebtConversionProcessData processData)
        {
            processData = new DebtConversionProcessData();
            if (DebtConversionTypeEnum.Conversion == type)
            {
                processData.AccountInfo = accountDict[data.AccountNumber];
                return true;
            }

            processData = CacheBase.Receive<DebtConversionProcessData>(data.AccountNumber);
            if (processData == null)
            {
                processData = new DebtConversionProcessData();

                // GET DATA ODS
                if (GetAccountInfo(new List<string> { data.AccountNumber }, out AccountInfoData accountInfoData))
                {
                    LogController.LogTrace(requestId, $"AccountNumber {data.AccountNumber} is not found.");
                    return false;
                }

                processData.AccountInfo = accountInfoData.Data[0];

                if (System.Enum.TryParse(data.ProcessName, out DebtConversionEnum process))
                {
                    processData.ProcessName = process;
                }
            }

            return true;
        }

        private bool ChangeAccount(string requestId, DebtConversionEnum process, DebtConversionData data)
        {
            OperationRequest operRequest = null;
            switch (process)
            {
                case DebtConversionEnum.CHANGE_ACCOUNT_STATUS:
                    operRequest = new OperationRequest
                    {
                        AccountNumber = data.AccountNumber,
                        Amount = (long)data.OverDraftAmount,
                        Type = OperationTypeEnum.DEBT_RESTRUCT_2
                    };
                    break;
                case DebtConversionEnum.FASMO_DISBURSEMENT_CLEARING:
                    operRequest = new OperationRequest
                    {
                        AccountNumber = data.AccountFasmoNumber,
                        Amount = (long)data.OverDraftAmount,
                        Type = OperationTypeEnum.FASMO_DISBURSEMENT,
                        MerchantId = data.MerchantId,
                        TerminalId = data.TerminalId,
                    };
                    break;
                case DebtConversionEnum.CREDIT_ADJUSTMENT:
                    operRequest = new OperationRequest
                    {
                        AccountNumber = data.AccountNumber,
                        Amount = (long)data.OverDraftAmount,
                        Type = OperationTypeEnum.CREDIT_ADJUSTMENT,
                    };
                    break;
            }

            return CMSBusiness.ChangeAccount(operRequest, requestId);
        }

        private bool IssuingFasmo(string requestId, DebtConversionData data, AccountInfo info)
        {
            ApplicationData applicationData = BuildApplicationData(info);
            if (applicationData == null)
            {
                LogController.LogError("IssuingFasmo build application data missing required fields.");
                return false;
            }

            if (CMSBusiness.IssuingFasmo(applicationData, out CardRegisterResponse accountRegisterResp, requestId))
            {
                data.AccountFasmoNumber = accountRegisterResp.AccountNumber;
                return true;
            }

            return false;
        }

        private bool DoDisbursment(DebtConversionData data, DebtConversionProcessData processData)
        {
            // Transfer
            DisbursementTransferRequest disbursementTransfer = processData.DisbursementTransfer;
            if (disbursementTransfer == null)
            {
                disbursementTransfer = new DisbursementTransferRequest()
                {
                    AccountNumber = data.AccountFasmoNumber,
                    DateTime = DateTime.Now,
                    Trace = FunctionBase.GetRandomNumber(6),
                    MerchantId = data.MerchantId,
                    TerminalId = data.TerminalId,
                    Amount = data.OverDraftAmount
                };
                if (CMSBusiness.DoDisbursementTransfer(disbursementTransfer, out DisbursementResponse transferResponse, disbursementTransfer.DateTime))
                {
                    disbursementTransfer.RefNum = transferResponse.RefNum;
                    processData.DisbursementTransfer = disbursementTransfer;
                    Thread.Sleep(TimeSpan.FromSeconds(Config.SleepFuncSecond));
                }
                else
                {
                    processData.SubProcess = DebtConversionEnum.DO_DISBURSEMENT_TRANSFER.ToString();
                    return false;
                }
            }

            // Completion
            var disbursementCompletion = new DisbursementCompletionRequest
            {
                AccountNumber = data.AccountFasmoNumber,
                Trace = FunctionBase.GetRandomNumber(6),
                OriginalTrace = disbursementTransfer.Trace,
                RefNum = disbursementTransfer.RefNum,
                DateTime = DateTime.Now,
                OriginalDateTime = disbursementTransfer.DateTime,
                MerchantId = data.MerchantId,
                TerminalId = data.TerminalId,
                Amount = data.OverDraftAmount,
            };
            bool result = CMSBusiness.DoDisbursementCompletion(disbursementCompletion, out _, disbursementCompletion.DateTime);
            if (!result)
            {
                processData.SubProcess = DebtConversionEnum.DO_DISBURSEMENT_COMPLETION.ToString();
                return false;
            }

            if (result && !string.IsNullOrEmpty(processData.SubProcess))
            {
                processData.SubProcess = null;
            }

            return true;
        }

        public CardData QueryCard(string requestId, string accountNumber)
        {
            CardData cardData = CMSBusiness.GetCardByAccountNumber(accountNumber);
            if (cardData != null)
            {
                LogController.LogTrace(requestId, $"AccountNumber {accountNumber} QueryCard with AccountStatus = {cardData.AccountStatus}, Overdraft = {cardData.OverdrafAmount}");
                return cardData;
            }
            LogController.LogTrace(requestId, $"AccountNumber {accountNumber} not found Card");
            return cardData;
        }

        #endregion

        #region BIND DATA

        private ApplicationData BuildApplicationData(AccountInfo info)
        {
            if (string.IsNullOrEmpty(info.ApplicationNumber)
                || string.IsNullOrEmpty(info.IdNumber)
                || string.IsNullOrEmpty(info.SurName)
                || string.IsNullOrEmpty(info.FirstName)
                || (info.ShiftLength == 0 || info.ShiftLength == 1))
            {
                LogController.LogError($"Account {info.AccountNumber} is invalid with shiftLength: {info.ShiftLength}");
                return null;
            }

            long.TryParse(info.CustomerNumber, out long cifNumber);
            return new ApplicationData
            {
                SchemeCode = Config.ProductId,
                CardType = Config.CardType,
                ApplicationNumber = info.ApplicationNumber,
                OverDraftAmount = info.OverDraft,
                CIFNumber = cifNumber,
                ShiftLength = info.ShiftLength - 1,
                IdNumber = info.IdNumber,
                IssueDatetime = info.IdIssueDate,
                CstIdIssuePlace = info.CstIdIssuePlace,
                SurName = info.SurName,
                FirstName = info.FirstName,
                BirthDatetime = info.Birthday,
                Gender = info.Gender,
                Email = info.Email,
                MobileNoCnttprmc = info.MobileNoCnttprmc,
                MobileNoCnttntfc = info.MobileNoCnttntfc,
                CstReferenceName = info.CstReferenceName,
                CstReferenceRelation = info.CstReferenceRelation,
                CstReferencePhoneNum = info.CstReferencePhone,
                CstCfcCompanyName = info.CstCfcCompanyName,
                RegionAdtphome = info.RegionAdtphome,
                CityAdtphome = info.CityAdtphome,
                StreetAdtphome = info.StreetAdtphome,
                PostalCodeAdtpbsna = info.PostalCodeAdtpbsna,
                PostalCodeAdtphome = info.PostalCodeAdtphome,
                PostalCodeAdtplgla = info.PostalCodeAdtplgla,
                RegionCodeAdtphome = info.RegionCodeAdtphome,
                RegionCodeAdtpbsna = info.RegionCodeAdtpbsna,
                RegionCodeAdtplgla = info.RegionCodeAdtplgla,
                RegionAdtplgla = info.RegionAdtplgla,
                CityAdtplgla = info.CityAdtplgla,
                StreetAdtplgla = info.StreetAdtplgla,
                RegionAdtpbsna = info.RegionAdtpbsna,
                CityAdtpbsna = info.CityAdtpbsna,
                StreetAdtpbsna = info.StreetAdtpbsna
            };
        }

        private List<DebtConversionData> BindDataInfo(string requestId, List<DebtConversionData> datas, Dictionary<string, AccountInfo> accountDict)
        {
            foreach (DebtConversionData data in datas)
            {
                data.ProcessName = DebtConversionEnum.CHECK_ACCOUNT_INFO.ToString();
                if (!accountDict.TryGetValue(data.AccountNumber, out AccountInfo info))
                {
                    LogController.LogTrace(requestId, $"Account {data.AccountNumber} not found info.");
                    data.ProcessStatus = DebtConversionProcessStatusEnum.INVALID.ToString();
                    continue;
                }

                if (info.IsFasmoAccount)
                {
                    LogController.LogTrace(requestId, $"Account {data.AccountNumber} is account fasmo = {info.IsFasmoAccount}");
                    data.ProcessStatus = DebtConversionProcessStatusEnum.INVALID.ToString();
                    continue;
                }

                LogController.LogTrace(requestId, $"Account {data.AccountNumber} BindDataInfo with AccountStatus {info.AccountStatus} and aging {info.AgingBucket} and overdraft {info.OverDraft} ");

                // validate and update process status
                if (FunctionBase.IsInArray(info.AccountStatus,
                        AccountStatusEnum.ACSTCLSD.ToString(),
                        AccountStatusEnum.ACSTDEBS.ToString(),
                        AccountStatusEnum.ACSTWOFF.ToString())
                        || Math.Abs(info.OverDraft) < Config.MinOverDraft
                        || info.AgingBucket.StartsWith("1b"))
                {
                    data.ProcessStatus = DebtConversionProcessStatusEnum.INVALID.ToString();
                    continue;
                }

                // update value latest
                data.OverDraftAmount = info.OverDraft;
                data.OverdueAmount = info.OverDue;
                data.Interest = info.IndueInterest;
                data.FeeAmount = info.Free;
                data.AgingBucket = info.AgingBucket;
                data.AccountStatus = info.AccountStatus;
                data.CustomerNumber = info.CustomerNumber;
                data.IdentifyNumber = info.IdNumber;
                data.ApplicationNumber = info.ApplicationNumber;
                data.ProcessStatus = DebtConversionProcessStatusEnum.PASSED.ToString();
            }

            DebtConversionContext.UpdateRange(datas);
            return datas.Where(x => DebtConversionProcessStatusEnum.INVALID.ToString() != x.ProcessStatus).ToList();
        }

        #endregion

        private void UpdateProcessStatus(DebtConversionData data, DebtConversionEnum processName,
                                        DebtConversionProcessStatusEnum processStatus, bool isRetry = false)
        {
            data.ProcessName = processName.ToString();
            data.ProcessStatus = processStatus.ToString();
            data.IsRetry = isRetry;
            DebtConversionContext.Update(data);
        }

    }
}
