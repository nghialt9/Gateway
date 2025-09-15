using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.OpesData;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Business
{
    public static class InsuranceBusiness
    {
        private static readonly string VCDPassPhrase = PluginSetting.Get(PluginSettingEnum.VCDPassPhrase);
        private static readonly string VCDPrivateKey = PluginSetting.Get(PluginSettingEnum.VCDPrivateKey);
        private static readonly string OpesPublicKey = PluginSetting.Get(PluginSettingEnum.OpesPublicKey);
        private static readonly string VCDInsRate = PluginSetting.Get(PluginSettingEnum.VCDInsRate);
        public static readonly JsonSerializerOptions JsonOption = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static bool Initial(string requestID, OpesRequestData opesRequestData, out OpesResponseData opesResponseData, out string dec)
        {
            opesResponseData = null;
            try
            {
                opesRequestData.TransactionId = FunctionBase.GetGUID();
                opesRequestData.InsRate = VCDInsRate;
                InsuranceContractData insuranceContractData = new InsuranceContractData
                {
                    TransactionId = opesRequestData.TransactionId,
                    PermanentAddress = opesRequestData.CustAddress,
                    DateOfBirth = opesRequestData.CustDob,
                    IdentityNumber = opesRequestData.CustID,
                    CustomerName = opesRequestData.CustName,
                    PhoneNumber = opesRequestData.CustPhone,
                    AgreementNo = opesRequestData.AgreementNo
                };

                bool result = SaveInsuranceContract(insuranceContractData, out dec);
                if (result == false)
                {
                    return false;
                }

                string data = JsonSerializer.Serialize(opesRequestData, JsonOption);
                byte[] byteData = Encoding.ASCII.GetBytes(data);

                byte[] byteKeyEn = Encoding.ASCII.GetBytes(OpesPublicKey);
                result = CryptographyBase.PgpEncrypt(byteData, byteKeyEn, out byte[] content);
                if (result == false)
                {
                    dec = "Mã hóa thất bại";
                    return false;
                }

                string response = new OpesService(requestID).Initial(Encoding.ASCII.GetString(content));
                byte[] byteKeyDe = Encoding.ASCII.GetBytes(VCDPrivateKey);
                Stream streamKeyDe = new MemoryStream(byteKeyDe);
                result = CryptographyBase.PgpDecrypt(Encoding.ASCII.GetBytes(response), streamKeyDe, VCDPassPhrase, out byte[] res, out dec);

                if (result)
                {
                    response = Encoding.ASCII.GetString(res);
                    LogController.LogTrace(requestID, response);
                    opesResponseData =
                        FunctionBase.Deserialize<OpesResponseData>(response);

                    if (opesResponseData.StatusCode == 0)
                    {
                        insuranceContractData.LinkRequestSign = opesResponseData.Content.ProposalUrl;
                        insuranceContractData.Mode = UpdateModeEnum.UpdateLink;
                        SaveInsuranceContract(insuranceContractData, out dec);
                        return true;
                    }

                    dec = opesResponseData.Message;
                }

                return false;
            }
            catch (Exception ex)
            {
                dec = ResponseEnum.Error;
                LogController.LogError(ex);
                return false;
            }
        }

        public static OpesResponseData Create(string requestID, OpesRequestData opesRequestData)
        {
            try
            {

            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return new OpesResponseData();
            }

            return new OpesResponseData();
        }

        public static bool SaveInsuranceContract(InsuranceContractData insuranceContractData, out string des)
        {
            des = string.Empty;
            try
            {
                insuranceContractData.CreatedAt = DateTime.Now;
                insuranceContractData.ModifiedAt = DateTime.Now;

                if (FunctionBase.IsLink(insuranceContractData.PdfPathUpload))
                {
                    if (GetLinkS3(insuranceContractData.PdfPathUpload,
                        insuranceContractData.IdentityNumber, out string url, out des) == false)
                    {
                        return false;
                    }

                    insuranceContractData.PdfPath = url;
                }

                PortalModuleContext.SaveInsuranceContractData(insuranceContractData);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static bool GetLinkS3(string link, string identity, out string url, out string des)
        {
            url = des = string.Empty;
            byte[] images = FunctionBase.Download(link);
            if (images.Length > 0)
            {
                string fileName = $"{identity}_{FunctionBase.GetCurrentDateTime()}.{FileExtensionEnum.PDF}";
                return AmazonBusiness.Upload(fileName, images, out url);
            }

            des = "Link pdf không hợp lệ";
            return false;
        }
    }
}