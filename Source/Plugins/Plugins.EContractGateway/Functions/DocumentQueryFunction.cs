using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class DocumentQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string documentType = GetFieldValue(PluginFieldEnum.DocumentType);

            if (string.IsNullOrWhiteSpace(cifNumber) ||
                !FunctionBase.IsInArray(
                    documentType,
                    DocumentTypeEnum.EContract,
                    DocumentTypeEnum.EForm))
            {
                return;
            }

            bool result = EContractBusiness.DocumentQuery(RequestID, cifNumber, documentType,
                out DocumentUrlData data,
                out string statusCode,
                out string message);

            ResponseCode = statusCode;
            Description = message;
            if (result)
            {
                Content = data;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}