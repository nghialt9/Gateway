using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Business
{
    public class PCBBusiness : SocketPoolBusiness
    {
        private static string SocketAddress => PluginSetting.Get(PluginSettingEnum.PCBSocketAddress);
        private static int SocketPort => PluginSetting.Get<int>(PluginSettingEnum.PCBSocketPort);

        private PCBBusiness() : base(SocketAddress, SocketPort, 1)
        {
        }

        public static bool SendMessage(LeadImportData request)
        {
            PCBRequestData pcbRequest = new PCBRequestData();
            pcbRequest.FullName = request.FullName;
            pcbRequest.Gender = request.Gender;
            pcbRequest.IDCard = request.IdentityNumber;
            pcbRequest.IdentifyCard = request.OldIdentityNumber;
            pcbRequest.PhoneNumber = request.PhoneNumber;
            pcbRequest.MainFullAddress = request.FullAddress;
            pcbRequest.DateOfBirth = request.DateTimeBirth.ToString("ddMMyyyy");
            pcbRequest.AmountFinancedCapital = FunctionBase.ToString(request.RequestLimit);
            pcbRequest.AccountQuery = request.CardType;

            return new PCBService(request.RequestID).Execute(pcbRequest, out _);
        }

        public static bool SendMessage(LeadImportData request, out string pcbResult)
        {
            return new PCBSoapService(request.RequestID).SendMessage(request, out pcbResult);
        }

        public static void SendMessage(string requestID, string applicationNumber, string pcbResult)
        {
            string message = $"{applicationNumber}~{pcbResult}~<EOF>";
            SocketData socketData = new SocketData(requestID, message);

            new PCBBusiness().ExecuteOnTime(socketData);
        }

        private void Execute(SocketData socketData)
        {
            ExecuteOnTime(socketData);
        }
    }
}