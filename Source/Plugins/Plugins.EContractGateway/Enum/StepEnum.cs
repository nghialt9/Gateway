using System;
using System.Collections.Generic;

namespace Plugins.EContractGateway.Enum
{
    /// <summary>
    ///     Backend self define, response for mobile know current step, next step screen
    /// </summary>
    public static class StepEnum
    {
        /// <summary>
        ///     Have draft record but refuse data at SAVIS
        /// </summary>
        public const int Draft = 0;

        /// <summary>
        ///     Both VC and customer signed<br />
        ///     EContract status = 3<br />
        ///     <b>NOTE: </b> VC have default 2 days to sign (update to Done) before it expire (update to VCExpire)
        /// </summary>
        public const int Done = 1;

        /// <summary>
        ///     Wait for customer sign<br />
        ///     EContract status = 1, state = VC_CHOKH_KY, NOT expired <br />
        ///     <b>NOTE: </b>Customer have default 3 days to sign (update to VCApprove) before it expire (update to
        ///     EContractSignExpire)
        /// </summary>
        public const int EContractInProcess = 2;

        /// <summary>
        ///     Customer has created eForm<br />
        ///     EFormStatus = 1
        /// </summary>
        public const int EFormCreate = 3;

        /// <summary>
        ///     Customer has signed eForm<br />
        ///     EFormStatus = 3
        /// </summary>
        public const int EFormSign = 4;

        /// <summary>
        ///     Customer have default 3 days to sign (update to VCApprove) before it expire (update to EContractSignExpire)
        ///     EContract status = 1, state = VC_CHOKH_KY, expired<br />
        /// </summary>
        public const int EContractSignExpire = 5;

        /// <summary>
        ///     Customer request OTP for sign contract
        /// </summary>
        public const int EContractRequestSign = 6;

        /// <summary>
        ///     Customer reject sign contract
        ///     EContract status = 2, state = VC_CHOKH_KY<br />
        /// </summary>
        public const int EContractRejectSign = 7;

        /// <summary>
        ///     Customer confirm OTP to sign contract
        /// </summary>
        public const int EContractConfirmSign = 8;

        /// <summary>
        ///     Customer sign completed, wait for appraiser approve
        ///     <b>NOTE: </b>Appraiser have default 2 days to approve (update to VCApprove) before it expire (update to VCExpire)
        ///     <br />
        /// </summary>
        public const int EContractCompleteSign = 9;

        /// <summary>
        ///     Appraiser reject contract
        ///     EContract status = 2, state = VC_CHOTHAMDINH
        /// </summary>
        public const int VCReject = 10;

        /// <summary>
        ///     VCApprove: Customer has signed and wait for Appraiser approve contract
        ///     EContract status = 1, state = VC_CHOTHAMDINH, NOT expired<br />
        ///     <b>NOTE: </b>Appraiser have default 2 days to approve (update to VCApprove) before it expire (update to VCExpire)
        ///     <br />
        /// </summary>
        public const int VCApprove = 11;

        /// <summary>
        ///     VCSignExpire: Appraiser have default 2 days to approve (update to VCApprove) before it expire (update to VCExpire)
        ///     <br />
        ///     EContract status = 1, state = VC_CHOTHAMDINH, expired<br />
        /// </summary>
        public const int VCSignExpire = 12;

        /// <summary>
        ///     DeviceUpdate: mobile detect change device to update
        /// </summary>
        public const int DeviceUpdate = 13;

        /// <summary>
        /// CardActive: goto card active screen
        /// </summary>
        public const int CardActive = 14;

        /// <summary>
        /// EContractProcessSign: goto waiting eContract sign screen after customer submit confirm otp
        /// </summary>
        public const int EContractProcessSign = 15;

        private static readonly Dictionary<int, string> StepDictionary = new Dictionary<int, string>
        {
            { Draft, "HĐ nháp" },
            { Done, "HĐ hoàn tất" },
            { EContractInProcess, "Chờ KH ký HĐ" },
            { EFormCreate, "Chờ KH ký EForm" },
            { EFormSign, "KH đã ký EForm" },
            { EContractSignExpire, "HĐ hết hạn ký" },
            { EContractRequestSign, "KH đã yêu cầu ký" },
            { EContractRejectSign, "KH từ chối ký" },
            { EContractCompleteSign, "KH đã ký" },
            { VCReject, "VC từ chối phê duyệt" },
            { VCApprove, "Chờ VC ký" },
            { VCSignExpire, "HĐ hết hạn bổ sung" },
            { DeviceUpdate, "Xác nhận thay đổi thiết bị" },
            { CardActive, "Kích hoạt thẻ" },
            { EContractProcessSign, "Chờ kết quả ký" },
        };

        /// <summary>
        ///     Get Step description
        /// </summary>
        /// <param name="step"></param>
        /// <returns></returns>
        public static string GetStepDescription(this int step)
        {
            return StepDictionary.TryGetValue(step, out string value) ? value : string.Empty;
        }

        /// <summary>
        ///     Get next step for screen
        /// </summary>
        /// <param name="currentStep"></param>
        /// <returns></returns>
        public static int GetNextStep(this int currentStep)
        {
            int nextStep;
            switch (currentStep)
            {
                case EContractInProcess:
                    nextStep = EFormCreate;
                    break;
                case DeviceUpdate:
                    nextStep = EContractRequestSign;
                    break;
                case EFormCreate:
                    nextStep = EFormSign;
                    break;
                case EFormSign:
                    nextStep = EContractRequestSign;
                    break;
                case EContractCompleteSign:
                    nextStep = CardActive;
                    break;
                default:
                    nextStep = EContractInProcess;
                    break;
            }

            return nextStep;
        }

        /// <summary>
        ///     Get step base on contract status, state
        /// </summary>
        /// <param name="eContractStatus"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public static int GetStep(int eContractStatus, string state)
        {
            switch (eContractStatus)
            {
                // Completed
                case DocumentStatusEnum.Done:
                    return Done;

                // Just created newest eContract, not create eForm yet
                case DocumentStatusEnum.Processing when state == DocumentStateEnum.WaitForCustomerSign:
                    return EContractInProcess;
                // EContract was rejected
                case DocumentStatusEnum.Cancel when state == DocumentStateEnum.WaitForCustomerSign:
                    return EContractRejectSign;

                // Wait for approve
                case DocumentStatusEnum.Processing when state == DocumentStateEnum.WaitForAppraisal:
                    return EContractCompleteSign;

                // Appraise approved
                case DocumentStatusEnum.Processing when state == DocumentStateEnum.WaitForCompanySign:
                    return VCApprove;

                // Appraise rejected
                case DocumentStatusEnum.Cancel when state == DocumentStateEnum.WaitForAppraisal:
                    return VCReject;

                default:
                    return Draft;
            }
        }

        /// <summary>
        ///     Case has no expire: Done, Reject sign from customer, Reject from appraiser
        /// </summary>
        public static bool IsExpireStep(
            int eContractStatus, 
            string eContractState, 
            DateTime signExpireDateTime,
            out int? step, 
            out string reason)
        {
            step = null;
            reason = null;

            DateTime now = DateTime.Now;
            bool isExpire = signExpireDateTime <= now &&
                            DocumentStatusEnum.Done != eContractStatus &&
                            DocumentStatusEnum.Cancel != eContractStatus;

            if (isExpire)
            {
                step = eContractState == DocumentStateEnum.WaitForCustomerSign ? EContractSignExpire : VCSignExpire;
                reason = "Hợp đồng hết hạn xử lý";
            }

            return isExpire;
        }
    }
}