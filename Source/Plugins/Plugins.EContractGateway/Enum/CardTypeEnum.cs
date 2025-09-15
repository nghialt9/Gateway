using System.Collections.Generic;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Extension;

namespace Plugins.EContractGateway.Enum
{
    /// <summary>
    ///     Card type to detect contract type
    /// </summary>
    public static class CardTypeEnum
    {
        public const string StudentType = "VC_DDNPHVSDTV_SV";
        public const string HouseHoldType = "VC_DDNPHVSDTV_TD";
        public const string SalaryType = "VC_DDNPHVSDTV_TL";
        public const string NonInsuranceType = "VC_DDNPHVSDTV_KBH";
        public const string Fasmo06Type = "VC_DDNPHVSDTV_FASMO06";
        public const string DisbursementType = "VC_GIAINGAN";

        private static readonly Dictionary<string, string> DocumentTypeName = new Dictionary<string, string>
        {
            { StudentType, "Đơn đề nghị - KH sinh viên" },
            { HouseHoldType, "Đơn đề nghị - KH tự doanh" },
            { SalaryType, "Đơn đề nghị - KH hưởng lương" },
            { NonInsuranceType, "Đơn đề nghị - KH không bảo hiểm"},
            { Fasmo06Type, "Đơn đề nghị - KH vay Fasmo06"},
            { DisbursementType, "Hợp đồng giải ngân"}
        };

        public static readonly InsensitiveList StudentCards;
        public static readonly InsensitiveList HouseHoldCards;
        public static readonly InsensitiveList NonInsuranceCards;
        public static readonly InsensitiveList Fasmo06Loans;

        static CardTypeEnum()
        {
            StudentCards = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardStudents);
            HouseHoldCards = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardHouseHolds);
            NonInsuranceCards = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardNonInsurances);
            Fasmo06Loans = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardFasmo06s);
        }

        /// <summary>
        ///     Get card type description
        /// </summary>
        public static string GetDescription(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
            {
                return string.Empty;
            }

            return DocumentTypeName.ContainsKey(type) ? DocumentTypeName[type] : string.Empty;
        }
    }
}