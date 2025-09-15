using System.Collections.Generic;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class SaleConsultantQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            return;

            string email = GetFieldValue("SaleConsultant").ToLower();

            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (email == "ngoducphu.hoa@vietcredit.com.vn")
            {
                dictionary.Add("FullName", "Ngô Đức Phú Hòa");
                dictionary.Add("PhoneNumber", "0935551287");
            }
            else if(email == "huynhhuu.loc@vietcredit.com.vn")
            {
                dictionary.Add("FullName", "Huỳnh Hữu Lộc");
                dictionary.Add("PhoneNumber", "0903049926");
            }

            if (dictionary.Keys.Count > 0)
            {
                Content = dictionary;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}