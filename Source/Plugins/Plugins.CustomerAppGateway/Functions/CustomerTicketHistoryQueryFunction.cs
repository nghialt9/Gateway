using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerTicketHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string fromDate = GetFieldValue(PluginFieldEnum.FromDate);
            string toDate = GetFieldValue(PluginFieldEnum.ToDate);
            string ticketHistoryType = GetFieldValue(PluginFieldEnum.TicketHistoryType);
            bool result;

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.CIFNumber != cifNumber)
            {
                return;
            }


            switch (ticketHistoryType)
            {
                case TicketHistoryTypeEnum.CustomerUpdateInfoTicket:
                    result = CRMBusiness.GetListTicket(RequestID,cifNumber,ticketHistoryType,fromDate,toDate, out List<TicketData> tickets , out string responseCode, out string description);
                    Content = tickets;
                    ResponseCode = responseCode;
                    Description = description;
                    break;
                case TicketHistoryTypeEnum.UpdatePinTicket:
                    Dictionary<string, object> dic1 = new Dictionary<string,object>();

                    var pinTicket1 = new
                    {
                        Description = "Quý khách đã thay đổi PIN thành công",
                        CreateDateTime = "12 giờ 34 phút, 20/09/2023",
                        Location = "APP VietCredit",
                    };

                    var pinTicket2 = new
                    {
                        Description = "Quý khách đã thay đổi PIN thành công",
                        CreateDateTime = "12 giờ 34 phút, 20/09/2023",
                        Location = "ATM",
                    };
                    List<object> listResult = new List<object>();
                    listResult.Add(pinTicket1);
                    listResult.Add(pinTicket2);
                    
                    result = true;
                    Content = listResult;
                    ResponseCode = "200";
                    Description = "Thành công";
                    break;
            }
        }
    }
}