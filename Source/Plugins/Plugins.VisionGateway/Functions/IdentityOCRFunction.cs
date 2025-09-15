using Plugins.VisionGateway.Business;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Functions
{
    public class IdentityOCRFunction : MasterFunction
    {
        public override void Execute()
        {
            string imageFront = GetFieldValue("FrontImage");
            string imageBack = GetFieldValue("BackImage");

            if (FunctionBase.IsNullOrWhiteSpace(imageFront, imageBack))
            {
                return;
            }

            OCRRecordData record = new OCRRecordData();
            record.RequestID = RequestID;
            record.ImageFront = imageFront;
            record.ImageBack = imageBack;

            bool result = OCRBusiness.RequestIdentityOCR(record, out string message);

            if (result)
            {
                Content = record;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                Description = message;
            }
        }
    }
}