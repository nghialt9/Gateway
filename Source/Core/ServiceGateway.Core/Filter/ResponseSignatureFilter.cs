using ServiceGateway.Core.Business;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack;
using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class ResponseSignatureFilter : ResponseFilterAttribute
    {
        public override void Execute(IRequest request, IResponse response, object responseObject)
        {
            ResponseData responseInfo = (ResponseData) responseObject;
            Execute(response, responseInfo);
        }

        public static void Execute(IResponse response, ResponseData responseInfo)
        {
            if (string.IsNullOrWhiteSpace(responseInfo?.UserName))
            {
                return;
            }

            MerchantCredentialData merchantCredentialInfo =
                MerchantBusiness.GetCredentialInfo(responseInfo.UserName);
            if (merchantCredentialInfo == null)
            {
                return;
            }

            // Rebuild Request ID
            string prefixName = $"{merchantCredentialInfo.PrefixName}_";
            if (responseInfo.RequestID.StartsWith(prefixName))
            {
                responseInfo.RequestID = responseInfo.RequestID.Remove(0, prefixName.Length);
            }

            // Signature
            AddSignature(response, responseInfo, merchantCredentialInfo);
        }

        private static void AddSignature(
            IResponse response,
            ResponseData responseInfo,
            MerchantCredentialData merchantCredentialInfo)
        {
            string signData = $"{responseInfo.RequestID}{responseInfo.ResponseCode}{responseInfo.Data}";
            switch (merchantCredentialInfo.SignMethod)
            {
                case SignMethodEnum.SHA256:
                    signData = CryptographyBase.Hash(signData, merchantCredentialInfo.KeySign);
                    break;

                default:
                    signData = string.Empty;
                    break;
            }

            if (string.IsNullOrWhiteSpace(signData) == false)
            {
                response.AddHeader(FieldEnum.Signature, signData);
            }
        }
    }
}