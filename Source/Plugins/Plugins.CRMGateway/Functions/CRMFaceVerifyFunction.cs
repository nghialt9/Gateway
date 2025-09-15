using Plugins.CRMGateway.Business;

using ServiceGateway.Core.Functions;

namespace Plugins.CRMGateway.Functions
{
    public class CRMFaceVerifyFunction : MasterFunction
    {
        public override void Execute()
        {
            string imageSelfie = GetFieldValue("ImageSelfie");
            string applicationNumber = GetFieldValue("ApplicationNumber");

            VisionBusiness.VerifyFace(
                RequestID,
                imageSelfie,
                applicationNumber,
                out string content,
                out ResponseCode,
                out Description);

            Content = content;
        }
    }
}