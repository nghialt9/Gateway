using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Library.Global;
using ServiceStack.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class CustomerDisbursementRequestData
    {
        [IgnoreDataMember]
        public string RequestID { get; set; }

        [IgnoreDataMember]
        public int UserID { get; set; }

        [IgnoreDataMember]
        public string CIFNumber { get; set; }

        [DataMember]
        public int DisbursementID { get; set; }

        [DataMember]
        public string Step { get; set; }

        [DataMember]
        public string IdentityNumber { get; set; }

        [DataMember]
        public string OldIdentityNumber { get; set; }

        [DataMember]
        public string CustomerName { get; set; }

        [IgnoreDataMember]
        public string CustomerPhone { get; set; }

        [DataMember]
        public string AccountNumber { get; set; }

        [DataMember]

        public string ApplicationNumber { get; set; }

        [DataMember]
        public string AccountID { get; set; }

        [DataMember]
        public decimal AvailableLimitAmount { get; set; }

        [DataMember]
        public decimal RequestCreditAmount { get; set; }

        [DataMember]
        public int Term { get; set; }

        [DataMember]
        public string ReasonCode { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string BankCode { get; set; }

        [DataMember]
        public string BankName { get; set; }

        [DataMember]
        public string BankAccountNumber { get; set; }

        [DataMember]
        public string BankAccountName { get; set; }

        [DataMember]
        public string FaceUrl { get; set; }

        [DataMember]
        public string DeviceID { get; set; }

        [DataMember]
        public string DocUrl { get; set; }

        [DataMember]
        public JsonObject SignContent { get; set; }

        public bool IsCreateNew()
        {
            return DisbursementID == 0;
        }

        public CustomerDisbursementData CreateOrUpdateDisbursementData(CustomerDisbursementData disbursementData)
        {
            bool isNew = this.IsCreateNew();
            this.DisbursementID = this.DisbursementID;
            if (isNew || this.Step == CustomerDisbursementStepEnum.Init)
            {
                if (isNew)
                {
                    disbursementData = new CustomerDisbursementData();
                    disbursementData.Term = this.Term;
                    disbursementData.ReasonCode = this.ReasonCode;
                    disbursementData.Description = this.Description;
                    disbursementData.BankCode = this.BankCode;
                    disbursementData.BankName = this.BankName;
                    disbursementData.BankAccountNumber = this.BankAccountNumber;
                    disbursementData.BankAccountName = this.BankAccountName;
                    disbursementData.IdentityNumber = this.IdentityNumber;
                    disbursementData.CustomerName = this.CustomerName;
                    disbursementData.AccountNumber = this.AccountNumber;
                    disbursementData.AvailableLimitAmount = this.AvailableLimitAmount;

                    disbursementData.CIFNumber = this.CIFNumber;
                    disbursementData.CustomerPhone = this.CustomerPhone;
                    disbursementData.TicketID = 0;
                    disbursementData.FaceUrl = "";
                    disbursementData.DocUrl = "";
                    disbursementData.EContractCode = "";
                    disbursementData.DeviceID = this.DeviceID;
                    disbursementData.StepAPI = "";

                    disbursementData.HoldDateTime = "";
                    disbursementData.HoldTraceID = "";
                    disbursementData.HoldRefNum = "";
                    disbursementData.IsHoldCredit = false;

                    disbursementData.IsFundTimeout = false;
                    disbursementData.IsFundTransfer = false;
                    disbursementData.FundRefRequestID = "";
                    disbursementData.FundSettleDate = "";

                    disbursementData.CompletionDateTime = "";
                    disbursementData.CompletionTraceID = "";
                    disbursementData.IsCompletion = false;

                    disbursementData.ReversalDateTime = "";
                    disbursementData.ReversalTraceID = "";
                    disbursementData.IsReversal = false;

                    disbursementData.ErrorCode = "";
                    disbursementData.ErrorMsg = "";
                    disbursementData.Notes = "";

                    disbursementData.AccountID = this.AccountID;
                    disbursementData.ApplicationNumber = this.ApplicationNumber;
                    disbursementData.DateTimeCreate = FunctionBase.GetDateTimeModify();
                    disbursementData.RequestCreditAmount = this.RequestCreditAmount;
                }
                else
                {
                    disbursementData.DateTimeModify = FunctionBase.GetDateTimeModify();
                }

                disbursementData.Step = CustomerDisbursementStepEnum.Init;
                //disbursementData.DisbursementType = this.GetDisbursementType();
                disbursementData.DisbursementType = CustomerDisbursementTypeEnum.Normal;
                disbursementData.Status = CustomerDisbursementStatusEnum.Init;
            }
            else if (this.Step == CustomerDisbursementStepEnum.SignDisbursement)
            {
                disbursementData.Step = CustomerDisbursementStepEnum.SignDisbursement;
                disbursementData.DateTimeModify = FunctionBase.GetDateTimeModify();
            }
            else if (this.Step == CustomerDisbursementStepEnum.SignReject)
            {
                disbursementData.Step = CustomerDisbursementStepEnum.SignReject;
                disbursementData.DateTimeModify = FunctionBase.GetDateTimeModify();
            }
            else if (this.Step == CustomerDisbursementStepEnum.Face)
            {
                disbursementData.FaceUrl = this.FaceUrl;
                //disbursementData.DocUrl = this.DocUrl;
                disbursementData.Step = CustomerDisbursementStepEnum.Face;
                disbursementData.DateTimeModify = FunctionBase.GetDateTimeModify();

            }
            return disbursementData;
        }

        public string GetDisbursementType()
        {
            if (RequestCreditAmount > DisbursementBusiness.DisbursementRuleAmount)
            {
                return CustomerDisbursementTypeEnum.Normal;
            }
            return CustomerDisbursementTypeEnum.Auto;
        }

        public string GetDisbursementType(decimal requestAmount)
        {
            if (requestAmount > DisbursementBusiness.DisbursementRuleAmount)
            {
                return CustomerDisbursementTypeEnum.Normal;
            }
            return CustomerDisbursementTypeEnum.Auto;
        }

        #region Validate
        public ValidationResult Validate()
        {
            if (FunctionBase.IsInArray(Step,
                CustomerDisbursementStepEnum.Init,
                CustomerDisbursementStepEnum.Face,
                CustomerDisbursementStepEnum.SignDisbursement,
                CustomerDisbursementStepEnum.SignRequest,
                CustomerDisbursementStepEnum.SignConfirm) == false)
            {
                return new ValidationResult("Bước thao tác không hợp lệ");
            }

            switch (Step)
            {
                case CustomerDisbursementStepEnum.Init:
                    return ValidateInit();
                case CustomerDisbursementStepEnum.Face:
                    return ValidateFace();
                case CustomerDisbursementStepEnum.SignDisbursement:
                case CustomerDisbursementStepEnum.SignRequest:
                case CustomerDisbursementStepEnum.SignConfirm:
                    return ValidationResult.Success;
                default:
                    throw new InvalidOperationException("Dữ liệu nhập vào không hợp lệ");
            }
        }

        public ValidationResult Validate(CustomerDisbursementData disbursementData)
        {
            if (Step == CustomerDisbursementStepEnum.Init
                && disbursementData.Step == CustomerDisbursementStepEnum.Init)
            {
                return ValidationResult.Success;
            }

            if (Step == CustomerDisbursementStepEnum.Face)
            {
                if (disbursementData.Status == CustomerDisbursementStatusEnum.Processing)
                {
                    return new ValidationResult("DVKH đang xử lý");
                }
                ValidateFace();
            }

            return ValidationResult.Success;
        }

        private ValidationResult ValidateInit()
        {
            if (FunctionBase.IsNullOrWhiteSpace(IdentityNumber) ||
                FunctionBase.IsInArray(IdentityNumber.Length, 9, 12) == false)
            {
                return new ValidationResult("CMND/CCCD không hợp lệ.");
            }

            if (FunctionBase.IsNullOrWhiteSpace(CustomerName) ||
               CustomerName.Split(' ').Length == 1)
            {
                return new ValidationResult("Họ và Tên không hợp lệ, phải có ít nhất hai từ trở lên");
            }

            if (FunctionBase.IsNullOrWhiteSpace(AccountNumber))
            {
                return new ValidationResult("Vui lòng nhập Số tài khoản vay");
            }
            //if (FunctionBase.IsNullOrWhiteSpace(ReasonCode))
            //{
            //    return new ValidationResult("Vui lòng chọn Mục đích giải ngân");
            //}
            if (FunctionBase.IsNullOrWhiteSpace(Description))
            {
                return new ValidationResult("Vui lòng nhập Nội dung giải ngân");
            }
            if (FunctionBase.IsNullOrWhiteSpace(BankCode))
            {
                return new ValidationResult("Vui lòng chọn Ngân hàng");
            }
            if (FunctionBase.IsNullOrWhiteSpace(BankName))
            {
                return new ValidationResult("Vui lòng chọn Ngân hàng");
            }
            if (FunctionBase.IsNullOrWhiteSpace(BankAccountNumber))
            {
                return new ValidationResult("Vui lòng nhập Số tài khoản");
            }
            if (FunctionBase.IsNullOrWhiteSpace(BankAccountName))
            {
                return new ValidationResult("Vui lòng nhập Tên chủ tài khoản");
            }
            if (FunctionBase.IsNullOrWhiteSpace(DeviceID))
            {
                return new ValidationResult("Vui lòng cung cấp mã thiết bị");
            }
            if (Term < 1)
            {
                return new ValidationResult("Kỳ hạn vay không hợp lệ");
            }
            if (AvailableLimitAmount < 0)
            {
                return new ValidationResult("Hạn mức khả dụng không hợp lệ");
            }
            if (RequestCreditAmount < 0 || RequestCreditAmount > AvailableLimitAmount)
            {
                return new ValidationResult("Số tiền giải ngân không hợp lệ");
            }
            if (FunctionBase.IsNullOrWhiteSpace(CIFNumber))
            {
                return new ValidationResult("Số định danh tài khoản không hợp lệ");
            }
            if (FunctionBase.IsNullOrWhiteSpace(AccountID))
            {
                return new ValidationResult("Số tài khoản không hợp lệ");
            }
            if (FunctionBase.IsNullOrWhiteSpace(ApplicationNumber))
            {
                return new ValidationResult("Số APP không hợp lệ");
            }
            return ValidationResult.Success;
        }

        private ValidationResult ValidateFace()
        {
            if (DisbursementID <= 0)
            {
                return new ValidationResult("Mã hồ sơ vay không hợp lệ");
            }

            if (FunctionBase.IsNullOrWhiteSpace(FaceUrl))
            {
                return new ValidationResult("Vui lòng gửi Ảnh chân dung");
            }
            return ValidationResult.Success;
        }

        private ValidationResult ValidateDoc()
        {
            try
            {
                if (FunctionBase.IsNullOrWhiteSpace(DocUrl))
                {
                    return new ValidationResult("Vui lòng gửi Hình ảnh chứng từ");
                }
                List<string> files = FunctionBase.Deserialize<List<string>>(DocUrl);
                if (files.Count == 0)
                {
                    return new ValidationResult("Vui lòng gửi Hình ảnh chứng từ");
                }
            }
            catch
            {
                return new ValidationResult("Vui lòng gửi Hình ảnh chứng từ");
            }
            return ValidationResult.Success;
        }
        #endregion
    }
}
