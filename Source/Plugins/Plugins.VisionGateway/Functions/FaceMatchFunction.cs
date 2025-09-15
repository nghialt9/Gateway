using System.Collections.Generic;
using Plugins.VisionGateway.Business;
using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Functions
{
    public class FaceMatchFunction : MasterFunction
    {
        public override void Execute()
        {
            string imageSelfie = GetFieldValue("ImageSelfie");
            string imageIdentity = GetFieldValue("ImageIdentity");

            if (FunctionBase.IsNullOrWhiteSpace(imageSelfie, imageIdentity))
            {
                return;
            }

            KYCRecordData record = new KYCRecordData();
            record.RequestID = RequestID;
            record.ImageSelfie = imageSelfie;
            record.ImageIdentity = imageIdentity;
            record.RecordType = KYCEnum.Match;
            record.DateTimeCreate = FunctionBase.GetDateTimeModify();

            bool result = KYCBusiness.RequestKYC(record);
            if (result)
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add(nameof(record.Result), record.Result);
                content.Add(nameof(record.ScorePercent), record.ScorePercent);
                content.Add(nameof(record.ScoreConfident), record.ScoreConfident);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}