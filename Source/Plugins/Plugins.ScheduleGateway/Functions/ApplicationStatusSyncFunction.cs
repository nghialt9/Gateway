using System.Collections.Generic;

using Plugins.ScheduleGateway.Business;
using Plugins.ScheduleGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ScheduleGateway.Functions
{
    public class ApplicationStatusSyncFunction : MasterFunction
    {

        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            bool result = ApplicationBusiness.SyncApplicationStatus(applicationNumber);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}