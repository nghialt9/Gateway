using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.NotificationGateway.Functions
{
    public class NotifyQueryFunction : MasterFunction
    {
        protected new FilterReq RequestContent;

        public override void Execute()
        {
            var results = NotificationBusiness.GetLog(RequestContent);
            if (results != null)
            {
                Content = results;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
            else
            {
                Content = results;
                ResponseCode = ResponseEnum.NotFound;
                Description = "Không tìm thấy dữ liệu!";
            }
        }
    }
}
