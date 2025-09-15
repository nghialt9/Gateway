using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationTicketConnectFunction : MasterFunction
    {
        public override void Execute()
        {
            string agentID = GetFieldValue("AgentID");
            string customerUsername = GetFieldValue("Username");

            if (FunctionBase.IsNullOrWhiteSpace(agentID, customerUsername))
            {
                return;
            }

            bool result = VideoTicketBusiness.IsAllowCall( customerUsername, agentID);

            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add("IsAllowCall", result);

            Content = content;
            ResponseCode = ResponseEnum.Success;
        }
    }
}