using Newtonsoft.Json;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.DataModels.CRMService;
using Plugins.CreditVerificationGateway.Models.DataModels.PCBService;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using Plugins.CreditVerificationGateway.Models.ResponseModels;
using Plugins.CreditVerificationGateway.Providers;
using Plugins.CreditVerificationGateway.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Xml;

namespace Plugins.CreditVerificationGateway.Business
{
    public static class CreditBusiness
    {
        public static bool BlacklistCheck(string requestId, BlacklistCheckRequestData req, out BusinessResponseData res)
        {
            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if (!isValid)
                {
                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                string condition = req.GetValidValue();
                CRMService service = new CRMService(requestId);
                CRMBlacklistCheckResponseData response = service.BlackListCheck(condition.Trim());

                if(response.ResponseCode != 200)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                res = BusinessResponseData.Succeed(new BlacklistCheckResponseData
                {
                    IsInBlacklist = response.BlackListIndividuals.Count > 0,
                });

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                res = BusinessResponseData.Error;
                return false;
            }
        }

        public static bool CICS37Check(string requestId, CICS37CheckRequestData req, out BusinessResponseData res)
        {
            ApiCallLogData log = new ApiCallLogData
            {
                RequestId = requestId,
                ApiName = "CICS37Check",
                Partner = req.Partner,
                CustomerId = $"{req.IdentifyCard}|{req.OldIdentifyCard}",
                CustomerPhone = req.PhoneNumber,
                RequestToService = null,
                ResponseFromService = null,
                Request = FunctionBase.Serialize(req),
                Response = null,
                Succeed = false,
                ResponseTime = null,
                IsBilled = true,
                Amount = 1000,
                CreatedAt = DateTime.Now,
            };

            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if (!isValid)
                {
                    log.ResponseTime = DateTime.Now;
                    log.ErrorTrace = validateMessage;
                    SaveLog(log);

                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                PCBService service = new PCBService(requestId);
                QueryCicS37VegaResponseData responseApi = service.QueryCicS37Vega(new QueryCicS37RequestData
                {
                    FullName = req.FullName,
                    Gender = req.Gender,
                    IDCard = req.IdentifyCard,
                    IdentifyCard = req.OldIdentifyCard,
                    MainFullAddress = req.MainFullAddress,
                    DateOfBirth = req.DateOfBirth,
                    PhoneNumber = req.PhoneNumber,
                    AccountQuery = req.PhoneNumber,
                }, log);

                if (responseApi.ErrorType.ToUpper() == "AUTHENTICATION ERROR")
                {
                    log.ResponseTime = DateTime.Now;
                    log.ErrorTrace = "Authentication Error";
                    log.Succeed = false;
                    SaveLog(log);
                    res = BusinessResponseData.UnAuthorized;
                    return false;
                }

                if (responseApi.Status != "Successed")
                {
                    throw new Exception("call QueryCicS37Vega failed");
                }

                if (FunctionBase.IsNullOrWhiteSpace(responseApi.CICCode))
                {
                    log.ResponseTime = DateTime.Now;
                    log.ErrorTrace = "api succed but no content";
                    log.Succeed = true;
                    SaveLog(log);

                    res = BusinessResponseData.NoContent;
                    return false;
                }

                // mapping
                CICS37CheckResponseData response = new CICS37CheckResponseData
                {
                    CICCode = string.Empty + responseApi.CICCode,
                    IdentifyNumber = string.Empty + responseApi.IdentifyNumber,
                    BusinessRegistry = string.Empty + responseApi.BusinessRegistry,
                    FullName = string.Empty + responseApi.FullName,
                    Address = string.Empty + responseApi.Address,
                    CbLevel = string.Empty + responseApi.CbLevel,
                    Content = string.Empty + responseApi.Content,
                    DataDate = string.Empty + responseApi.DataDate,
                };

                log.Succeed = true;
                log.Response = FunctionBase.Serialize(response);
                log.ResponseTime = DateTime.Now;

                res = BusinessResponseData.Succeed(response);
                SaveLog(log);

                return true;
            }
            catch (Exception ex)
            {
                res = BusinessResponseData.Error;

                log.ErrorTrace = ex.ToString();
                log.ResponseTime = DateTime.Now;
                SaveLog(log);

                return false;
            }
        }

        public static bool PCBCheck(string requestId, PCBCheckRequestData req, out BusinessResponseData res)
        {
            ApiCallLogData log = new ApiCallLogData
            {
                RequestId = requestId,
                ApiName = "PCBCheck",
                Partner = "" + req.Partner,
                CustomerId = $"{req.IdentifyCard}|{req.OldIdentifyCard}",
                CustomerPhone = req.PhoneNumber,
                RequestToService = null,
                ResponseFromService = null,
                Request = FunctionBase.Serialize(req),
                Response = null,
                Succeed = false,
                ResponseTime = null,
                IsBilled = true,
                Amount = 1000,
                CreatedAt = DateTime.Now,
            };

            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if(!isValid)
                {
                    log.ResponseTime = DateTime.Now;
                    log.ErrorTrace = validateMessage;
                    SaveLog(log);

                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                PCBService service = new PCBService(requestId);
                QueryPCBResponseData responseApi = service.QueryPCBVega(
                    new QueryPCBRequestData
                {
                    AccountQuery = req.PhoneNumber,
                    PhoneNumber = req.PhoneNumber,
                    DateOfBirth = req.DateOfBirth,
                    MainFullAddress = req.MainFullAddress,
                    FullName = req.FullName,
                    Gender = req.Gender,
                    IDCard = req.OldIdentifyCard,
                    IdentifyCard = req.IdentifyCard,
                }, log);

                if (responseApi.Status != "Successed")
                {
                    throw new Exception("call QueryPCBVega failed");
                }

                // don gian hoa data
                string pcbData = responseApi?.PcbData?.XmlDataRespone;
                long? pcbRIECCIREQOutputId = responseApi?.PcbData?.RiEcCiReqOutputId;

                // check no content
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(pcbData);

                if (xml.SelectSingleNode("//Subject/Matched") == null)
                {
                    log.ResponseTime = DateTime.Now;
                    log.ErrorTrace = "api succed but no content";
                    log.Succeed = true;
                    SaveLog(log);

                    res = BusinessResponseData.NoContent;
                    return false;
                }

                // mapping
                PCBCheckResponseData response = new PCBCheckResponseData
                {
                    RIECCIREQOutputId = pcbRIECCIREQOutputId.Value,
                    Data = string.Empty + (req.PCBFormatType == ContentEnum.JSON ? XmlToJson(pcbData) : pcbData),
                };

                log.Succeed = true;
                log.Response = FunctionBase.Serialize(response);
                log.ResponseTime = DateTime.Now;
                SaveLog(log);

                res = BusinessResponseData.Succeed(response);
                
                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                res = BusinessResponseData.Error;

                log.ErrorTrace = ex.ToString();
                log.ResponseTime = DateTime.Now;
                SaveLog(log);

                return false;
            }
        }

        public static bool CreditBalanceInquiry(string requestId, CreditBalanceInquiryRequestData req, out BusinessResponseData res)
        {
            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if (!isValid)
                {
                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                ODSContextResponse<CreditBalanceInquiryResponseData> response = ODSContext.CreditBalanceInquiry(req);
                LogController.LogTrace(requestId, response);

                if(response == null)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                if(response.Code == ResponseEnum.NotFound)
                {
                    res = BusinessResponseData.NoContent;
                    return false;
                }

                if(response.Code != ResponseEnum.Success)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                res = BusinessResponseData.Succeed(response.Data);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                res = BusinessResponseData.Error;

                return false;
            }
        }

        public static bool InternalDebtGroupCheck(string requestId, InternalDebtGroupCheckRequestData req, out BusinessResponseData res)
        {
            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if (!isValid)
                {
                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                ODSContextResponse<InternalDebtGroupCheckData> response = ODSContext.InternalDebtGroupCheck(req);
                LogController.LogTrace(requestId, response);

                if (response == null)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                if (response.Code == ResponseEnum.NotFound)
                {
                    res = BusinessResponseData.NoContent;
                    return false;
                }

                if (response.Code != ResponseEnum.Success)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                InternalDebtGroupCheckResponseData responseData = new InternalDebtGroupCheckResponseData
                {
                    Aging = string.Empty + (FunctionBase.IsNullOrWhiteSpace(response.Data.MaxOverDueDebt) ? response.Data.MaxDueDebt : response.Data.MaxOverDueDebt),
                    OverDueDate = string.Empty + response.Data.OverDueDate,
                };

                res = BusinessResponseData.Succeed(responseData);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                res = BusinessResponseData.Error;
                return false;
            }
        }

        public static bool DueBalanceInq(string requestId, DueBalanceInqRequestData req, out BusinessResponseData res)
        {
            try
            {
                bool isValid = req.IsValid(out string validateMessage);

                if (!isValid)
                {
                    res = BusinessResponseData.ClientError(validateMessage);
                    return false;
                }

                ODSContextResponse<DueBalanceInqData> response = ODSContext.DueBalanceInq(req);
                LogController.LogTrace(requestId, response);

                if (response == null)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                if (response.Code == ResponseEnum.NotFound)
                {
                    res = BusinessResponseData.NoContent;
                    return false;
                }

                if (response.Code != ResponseEnum.Success)
                {
                    res = BusinessResponseData.Error;
                    return false;
                }

                res = BusinessResponseData.Succeed(response.Data);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                res = BusinessResponseData.Error;
                return false;
            }
        }

        #region helpers
        private static string XmlToJson(string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            string jsonText = JsonConvert.SerializeXmlNode(doc);

            return jsonText;
        }
        
        private static void SaveLog(ApiCallLogData model)
        {
            try
            {
                ApplicationContext.AddApiCallLog(model);
            }
            catch(Exception ex)
            {
                LogController.LogError(ex);
            }
        }

        #endregion
    }
}
