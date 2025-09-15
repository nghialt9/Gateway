using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMUpdateTicketFromVappFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string note = GetFieldValue(PluginFieldEnum.Note);
            string rating = GetFieldValue(PluginFieldEnum.Rating);
            string callingID = GetFieldValue(PluginFieldEnum.ID);
            string quickNote = GetFieldValue(PluginFieldEnum.QuickNote);
            bool isCustomerRating = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsCustomerRating));

            bool result = CRMCustomerServiceBusiness.SendRatingToCRM(
                Request.RequestID,
                cifNumber,
                callingID,
                note,
                rating,
                quickNote,
                isCustomerRating,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
