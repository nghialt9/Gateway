using System;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Models;

namespace Plugins.ApplicationGateway.Business
{
    public static class ContactBusiness
    {
        private static readonly bool IsVerifyChipWithBCA = PluginSetting.Get<bool>(PluginSettingEnum.IsVerifyChipWithBCA);

        public static bool SaveChipIDData(string requestID, ChipIDData chipData)
        {
            bool result = PortalModuleContext.SaveChipIDData(chipData);
            if (Guid.TryParse(chipData.LoanApplicationID, out Guid loanId))
            {
                LoanApplicationContext.UpdateApplication(loanId, "", "", "", isNFC:true);
            }

            if (result && IsVerifyChipWithBCA)
            {
                RequestData requestInfo = new RequestData();
                requestInfo.RequestID = requestID;
                requestInfo.Function = FunctionAPIEnum.VerifyChipIDWithBCA;

                VerifyChipWithBCARequestData data = new VerifyChipWithBCARequestData();
                data.IDNumber = chipData.IDNumber;
                data.DOB = chipData.DateOfBirth;
                data.DOE = chipData.DateOfExpiry;
                data.ChipID = chipData.ChipID;
                requestInfo.Data = FunctionBase.Serialize(data);

                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                VerifyChipResponseData verifyChipResponseData = FunctionBase.Deserialize<VerifyChipResponseData>(responseInfo.Data);

                if(verifyChipResponseData == null || verifyChipResponseData.Result == null)
                {
                    return false;
                }

                return verifyChipResponseData.Result.Result;
            }

            return result;
        }

    }
}