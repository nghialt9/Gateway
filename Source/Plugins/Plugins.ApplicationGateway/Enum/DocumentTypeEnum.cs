using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Enum
{
    public static class DocumentTypeEnum
    {
        /// <summary>
        /// HÌNH ẢNH KHÁCH HÀNG VÀ SALE
        /// </summary>
        public const string CustomerAndSale = "D014";

        /// <summary>
        /// HÌNH ẢNH KHÁCH HÀNG
        /// </summary>
        public const string Customer = "D004";

        /// <summary>
        /// ĐƠN ĐỀ NGHỊ KIÊM HĐ PHÁT HÀNH THẺ
        /// </summary>
        public const int ConcurrentlyCardIssuanceContract = 0;

        /// <summary>
        /// TỜ TRÌNH THẨM ĐỊNH/PHIẾU THU THẬP THÔNG TIN
        /// </summary>
        public const int EvaluationInformationCollectionForm = 1;

        /// <summary>
        /// CHỨNG TỪ NHÂN THÂN
        /// </summary>
        public const int Identification = 2;

        /// <summary>
        /// HÌNH ẢNH KHÁCH HÀNG
        /// </summary>
        public const int CustomerImage = 3;

        /// <summary>
        /// CHỨNG TỪ THU NHẬP
        /// </summary>
        public const int ProofOfIncome = 4;

        /// <summary>
        /// CHỨNG TỪ ĐVCT
        /// </summary>
        public const int DocumentationDVCT = 5;

        /// <summary>
        /// TỜ TRÌNH THẨM ĐỊNH & PHÊ DUYỆT
        /// </summary>
        public const int AppraisalApprovalSubmission = 6;

        /// <summary>
        /// CHỨNG TỪ NHÂN THÂN BỔ SUNG
        /// </summary>
        public const int AdditionalIdentityDocuments = 7;

        /// <summary>
        /// HÌNH THẺ ATM
        /// </summary>
        public const int ATMCardPicture = 8;

        /// <summary>
        /// HÌNH DVCT 1
        /// </summary>
        public const int DVCTPicture1 = 9;

        /// <summary>
        /// HÌNH DVCT 2
        /// </summary>
        public const int DVCTPicture2 = 10;

        /// <summary>
        /// THÔNG TIN THUÊ BAO
        /// </summary>
        public const int SubscriberInformation = 11;

        /// <summary>
        /// GIẤY YÊU CẦU MUA BẢO HIỂM
        /// </summary>
        public const int InsuranceClaimForm = 12;

        private static readonly Dictionary<int, string> DescriptionDictionary = new Dictionary<int, string>
        {
            { ConcurrentlyCardIssuanceContract, "ĐƠN ĐỀ NGHỊ KIÊM HĐ PHÁT HÀNH THẺ" },
            { EvaluationInformationCollectionForm, "TỜ TRÌNH THẨM ĐỊNH/PHIẾU THU THẬP THÔNG TIN" },
            { Identification, "CHỨNG TỪ NHÂN THÂN" },
            { CustomerImage, "HÌNH ẢNH KHÁCH HÀNG" },
            { ProofOfIncome, "CHỨNG TỪ THU NHẬP" },
            { DocumentationDVCT, "CHỨNG TỪ ĐVCT" },
            { AppraisalApprovalSubmission, "TỜ TRÌNH THẨM ĐỊNH & PHÊ DUYỆT" },
            { AdditionalIdentityDocuments, "CHỨNG TỪ NHÂN THÂN BỔ SUNG" },
            { ATMCardPicture, "HÌNH THẺ ATM" },
            { DVCTPicture1, "HÌNH DVCT 1" },
            { DVCTPicture2, "HÌNH DVCT 2" },
            { SubscriberInformation, "THÔNG TIN THUÊ BAO" },
            { InsuranceClaimForm, "GIẤY YÊU CẦU MUA BẢO HIỂM" }
        };

        private static readonly Dictionary<string, string> StringDescriptionDictionary = new Dictionary<string, string>
        {
            { CustomerAndSale, "HÌNH ẢNH KHÁCH HÀNG VÀ SALE" },
            { Customer, "HÌNH ẢNH KHÁCH HÀNG" }
    };

        public static string GetDescription(int state)
        {
            return DescriptionDictionary.ContainsKey(state)
                ? DescriptionDictionary[state]
                : state.ToString();
        }

        public static string GetDescription(string state)
        {
            return StringDescriptionDictionary.ContainsKey(state)
                ? StringDescriptionDictionary[state]
                : state;
        }

        public static List<int> DocumentForTS = new List<int> { 7, 2, 3, 11 };
    }
}
