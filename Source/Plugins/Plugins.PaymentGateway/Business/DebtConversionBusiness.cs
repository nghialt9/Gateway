using Plugins.PaymentGateway.Models.DebtConversion;
using Plugins.PaymentGateway.Services;

namespace Plugins.PaymentGateway.Business
{
    public static class DebtConversionBusiness
    {
        public static bool ConvertPrincipalDebt(string requestId, DebtConversionRequest request, out string description)
        {
            return new DebtConversionService(requestId).ConvertPrincipalDebt(request, out description);
        }

    }
}
