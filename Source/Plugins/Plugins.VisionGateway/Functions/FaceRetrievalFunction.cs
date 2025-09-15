using Plugins.VisionGateway.Business;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Functions
{
    public class FaceRetrievalFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue("ApplicationNumber");
            string imageCustomers = GetFieldValue("ImageCustomers"); //R
            string imageReference = GetFieldValue("ImageReference");
            string imageCard = GetFieldValue("ImageCard");
            string imageDigital = GetFieldValue("ImageDigital");

            if (FunctionBase.IsNullOrWhiteSpace(
                applicationNumber,
                imageCustomers,
                imageReference,
                imageCard))
            {
                return;
            }

            FaceRecordData record = new FaceRecordData();
            record.RequestID = RequestID;
            record.ApplicationNumber = applicationNumber;
            record.CustomerImage = imageCustomers;
            record.ReferenceImage = imageReference;
            record.IdentityImage = imageCard;
            record.DigitalImage = imageDigital;
            record.DateTimeCreate = FunctionBase.GetDateTimeModify();

            bool result = FaceBusiness.SearchFace(record, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}