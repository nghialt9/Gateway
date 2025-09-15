using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Business
{
    public static class EventBusiness
    {
        public static void MonitorLog(MonitorData monitorInfo)
        {
            MessageQueueBusiness.SendToQueue(monitorInfo.QueueName, monitorInfo.Message);
        }
    }
}