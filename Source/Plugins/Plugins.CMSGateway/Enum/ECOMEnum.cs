using System.Collections.Generic;
using Plugins.CMSGateway.CMSPaymentSoap;

namespace Plugins.CMSGateway.Enum
{
    internal static class ECOMEnum
    {
        public const string CardID = "CardID";
        public const string MemNumber = "MemNumber";
        public const string FromDate = "FromDate";
        public const string ToDate = "ToDate";
        public const string IsOn = "IsOn";
        public const string Maker = "Maker";
        public const string ATM = "ATM";
        public const string POS = "POS";
        public const string ECOM = "ECOM";

        private static readonly Dictionary<string, restrictionTransType> DescriptionDictionary = new Dictionary<string, restrictionTransType>
        {
            { ECOM, restrictionTransType.ECOM },
            { POS, restrictionTransType.POS },
            { ATM, restrictionTransType.ATMCASH }
        };

        public static restrictionTransType GetDescription(string transactionType)
        {
            return DescriptionDictionary.ContainsKey(transactionType)
                ? DescriptionDictionary[transactionType]
                : restrictionTransType.ATMCASH;
        }
    }
}