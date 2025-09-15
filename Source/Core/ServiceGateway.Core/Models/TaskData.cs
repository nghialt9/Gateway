using System;
using System.Threading;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Models
{
    public class TaskData
    {
        public readonly string RequestID;
        public string TaskID;
        public readonly string TaskName;
        public readonly ThreadStart TaskAction;
        public readonly long DateTimeExpire;

        public TaskData(
            string requestID,
            string taskName,
            ThreadStart taskAction,
            int timeout = 0)
        {
            RequestID = requestID;
            TaskName = taskName;
            TaskAction = taskAction;


            // Set Expire Time
            timeout = FunctionBase.ConvertToSecond(
                timeout, ApplicationSetting.Get<int>(SettingEnum.TaskItemExpireIn));
            DateTimeExpire = long.Parse(DateTime.Now.AddMilliseconds(timeout).ToString(PatternEnum.DateTime));
        }
    }
}