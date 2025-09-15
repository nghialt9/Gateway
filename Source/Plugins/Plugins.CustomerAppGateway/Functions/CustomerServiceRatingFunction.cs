using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerServiceRatingFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string callingID = GetFieldValue(PluginFieldEnum.CallingID);
            string rating = GetFieldValue(PluginFieldEnum.Rating);
            string note = GetFieldValue(PluginFieldEnum.Note);
            string quickNote = GetFieldValue(PluginFieldEnum.QuickNote);
            bool isCustomerRating = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsCustomerRating));

            if (FunctionBase.IsNullOrWhiteSpace(callingID))
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(rating))
            {
                return;
            }

            bool result = CRMBusiness.SaveTicketRating(
                RequestID,
                cifNumber,
                note,
                callingID,
                rating,
                quickNote,
                isCustomerRating,
                out string responseCode,
                out string description);
            
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            } else
            {
                ResponseCode = responseCode;
                Description = description;
            }
        }
    }
}