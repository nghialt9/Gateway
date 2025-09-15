using Plugins.ESBGateway.Business;
using Plugins.ESBGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System.Threading;

namespace Plugins.ESBGateway.Functions
{
    public class ESBPushNotificationSMSFunction : MasterFunction
    {
        protected new List<PushNotificationSMSRequestData> RequestContent;

        public override void Execute()
        {
            if (RequestContent == null || RequestContent.Count == 0)
            {
                return;
            }

            Thread t = new Thread(() =>
            {
                ESBBusiness.PushNotificationSMS(RequestContent);
            });

            t.Start();

            ResponseCode = ResponseEnum.Success;
        }
    }
}