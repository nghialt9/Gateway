namespace ServiceGateway.Core.Controllers
{
    public abstract class MasterController
    {
        protected readonly string RequestID;


        protected MasterController(string requestID)
        {
            RequestID = requestID;
        }
    }
}