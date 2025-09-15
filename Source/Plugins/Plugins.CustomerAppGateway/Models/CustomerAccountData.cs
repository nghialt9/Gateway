using System;
using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerAccountData
    {
        public string CIFNumber { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public long AccountID { get; set; }
        public string AccountNumber { get; set; }
        public long CardID { get; set; }
        public string CardNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsVerifyEmail {get;set; }
        public bool IsShowVerifyEmail { get; set; }
        public string CardStatus { get; set; }
        public string CardType { get; set; }

        public string BranchCode { get; set; }

        public int UserID { get; set; }
        public string UserName { get; set; }
        public string AccessToken { get; set; }
        public string Avatar { get; set; }
        public string InvoiceDay { get; set; }

        public List<InvoiceData> Invoices { get; set; }

        /*
        
        add 2 field for checking list menu items 
         */
        public bool IsHasCard { get; set; }
        public bool IsHasFasmo { get; set; }
        public string CRMStatus { get; set; }

        public bool IsEnableSecurityToken { get; set; }
        public bool IsSyncContact { get; set; }
        public int TotalUnread { get; set; }

        public Dictionary<string, TicketData> Tickets { get; set; }


        public bool IsCardKYC => this.CardStatus != CardStatusEnum.PersonificationWaiting;

        public bool IsRequireCardKYC { get; set; }

        public bool RequireCardKYC()
        {
            TicketData ticket = null;
            bool isHasTicket = Tickets != null &&
                               Tickets.TryGetValue("CardKYC", out ticket);

            return IsCardKYC == false &&
                   (
                       isHasTicket == false ||
                       ticket?.RequestStatus != CRMTicketStatusEnum.Done03
                   );
        }


        /*
         * When card status is Force PIN Change, we can not determine is card activated.
         * So we detect card is activated by checking card status is not CSTS0012 (NotActivate).
         *
         * Note: Force PIN Change is happen when customer do reset PIN:
         * CSTS0000 => CSTS0014
         * CSTS0012 => CSTS0014
         */
        public bool IsCardActivate => this.CardStatus != CardStatusEnum.NotActivate;

        public bool IsMGM { get; set; }


        public object Dashboard { get; set; }
        public object Menu { get; set; }

        public string ApplicationGUID { get; set; }
        public bool IsHasLoanApplication => string.IsNullOrWhiteSpace(ApplicationGUID) == false;

        public object Contract { get; set; }
        public bool IsContractOnline { get; set; } = false;
        public bool IsContractSigned { get; set; } = false;
        public bool IsContractFinish { get; set; } = false;
        public bool IsContractEmbossedCard { get; set; } = false;
        public bool IsContractEmbossedCardTicketProcessing { get; set; } = false;

        public LivenessCheckData LivenessCheck { get; set; }

        public bool IsStaff { get; set; } = false;

        public bool IsRequestTelcoScoring { get; set; }
        public string TelcoScoring { get; set; }
        public bool IsSMS { get; set; }
        public string SMSModifiedAt { get; set; }        
        /// <summary>            
        /// Thông tin địa chỉ               
        /// </summary>
        public List<AddressInfo> AddressInfo { get; set; }                     
        /// <summary>         
        /// Ngày đóng thẻ  
        /// </summary>
        public DateTime? CloseDate { get; set; }
        /// <summary>
        /// Ngày đóng thẻ có lớn hơn 90 ngày hay không?
        /// </summary>
        public bool IsCloseLimit { get; set; }
        /// <summary>
        /// Trạng thái tài khoản
        /// </summary>
        public string AccountStatus { get; set; }
        /// <summary>
        /// Được tái cấp thẻ hay không?
        /// </summary>
        public bool IsRenewCard { get; set; }
        /// <summary>
        /// Đã ký HD hay chưa?
        /// </summary>
        public bool IsRenewCardSigned { get; set; }
        /// <summary>
        /// có chọn bảo hiểm không?
        /// </summary>
        public bool IsInsurance { get; set; }
        /// <summary>
        /// Đã ký PYC bảo hiểm chưa?
        /// </summary>
        public bool IsInsuranceSigned { get; set; }
        /// <summary>
        /// Hạn mức thẻ
        /// </summary>
        public decimal CardLimit { get; set; }
        /// <summary>
        /// Hạn mức thẻ mới
        /// </summary>
        public string RenewCreditLimit { get; set; }
        /// <summary>
        /// Tên in tên thẻ
        /// </summary>
        public string EmbossingName { get; set; }
    }

    /// <summary>
    /// Thông tin địa chỉ
    /// </summary>
    public class AddressInfo
    {
        public string AddressType { get; set; }
        public string Street { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
    }
}