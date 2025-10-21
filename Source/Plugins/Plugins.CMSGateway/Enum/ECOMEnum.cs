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
        public const int ECOMLimitDaily = 60000073; //UAT - 60000073,  Prod - 70000201
        public const int ECOMLimitTran = 60000071; //UAT - 60000071, Prod - 70000222

        private static readonly Dictionary<string, restrictionTransType> DescriptionDictionary = new Dictionary<string, restrictionTransType>
        {
            { ECOM, restrictionTransType.ECOM },
            { POS, restrictionTransType.POS },
            { ATM, restrictionTransType.ATMCASH }
        };

        private static readonly Dictionary<int, string> DescriptionDictionarys = new Dictionary<int, string>
        {
            { ECOMLimitDaily, "ECOM Limit Daily" },
            { ECOMLimitTran, "ECOM Limit Tran" }
        };

        public static restrictionTransType GetDescription(string transactionType)
        {
            return DescriptionDictionary.ContainsKey(transactionType)
                ? DescriptionDictionary[transactionType]
                : restrictionTransType.ATMCASH;
        }

        public static string GetDescription(int transactionType)
        {
            return DescriptionDictionarys.ContainsKey(transactionType)
                ? DescriptionDictionarys[transactionType]
                : "";
        }
    }
}