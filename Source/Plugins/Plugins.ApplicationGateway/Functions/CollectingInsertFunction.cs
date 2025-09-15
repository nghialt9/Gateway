using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;

namespace Plugins.ApplicationGateway.Functions
{
    public class CollectingInsertFunction : MasterFunction
    {
        protected new CollectingRequestData RequestContent;
        public override void Execute()
        {
            if (string.IsNullOrWhiteSpace(RequestContent.LoanApplicationID)
                || RequestContent.PersonalInfo == null
                || RequestContent.StudentInfo == null
                || RequestContent.StudyInfo == null
                || RequestContent.DocumentInfo == null)
            {
                return;
            }

            CollectingBusiness.Insert(RequestContent, out ResponseCode, out Description);
        }
    }
}