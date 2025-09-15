using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class FAQQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            Dictionary<string, List<FAQData>> faqs = new Dictionary<string, List<FAQData>>();
            
            faqs.Add(nameof(FAQEnum.HowToRegister), FAQBusiness.GetByType(FAQEnum.HowToRegister));
            faqs.Add(nameof(FAQEnum.HowToUse), FAQBusiness.GetByType(FAQEnum.HowToUse));

            Content = faqs;
            ResponseCode = ResponseEnum.Success;
        }
    }
}