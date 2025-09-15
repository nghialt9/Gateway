using System.Collections.Generic;

using Plugins.VisionGateway.Business;
using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Functions
{
    public class FaceVerifyFunction : MasterFunction
    {
        public override void Execute()
        {
            string imageSelfie = GetFieldValue("ImageSelfie");
            string applicationNumber = GetFieldValue("ApplicationNumber");

            if (FunctionBase.IsNullOrWhiteSpace(imageSelfie, applicationNumber))
            {
                return;
            }

            KYCRecordData record = new KYCRecordData();
            record.RequestID = RequestID;
            record.ApplicationNumber = applicationNumber;
            record.ImageSelfie = imageSelfie;
            record.RecordType = KYCEnum.Verify;
            record.DateTimeCreate = FunctionBase.GetDateTimeModify();

            bool result = KYCBusiness.VerifyFace(record);
            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add(nameof(record.Result), result);
            content.Add(nameof(record.ScoreConfident), record.ScoreConfident);
            content.Add(nameof(record.ScorePercent), record.ScorePercent);

            Content = content;
            ResponseCode = ResponseEnum.Success;
            Description = result ? string.Empty : record.ResponseMessage;
        }
    }
}