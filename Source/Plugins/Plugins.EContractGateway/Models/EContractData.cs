using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Tables;

using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Models
{
    [Table(EContractTable.TableEContracts)]
    public class EContractData
    {
        public EContractData()
        {
            Records = new List<EContractDetailData>();
        }

        [ForeignKey(nameof(EContractID))]
        public ICollection<EContractDetailData> Records { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long EContractID { get; set; }

        public string CIFNumber { get; set; }

        public string AccountNumber { get; set; }

        // Contracts
        public string WorkFlowCode { get; set; } = "VC_WF_CMS_CARD";
        public int Step { get; set; }
        public string State { get; set; }
        public int EContractStatus { get; set; }
        public string EContractStatusName { get; set; }
        public string EContractName { get; set; }
        public string EContractCode { get; set; }
        public string EContractTypeCode { get; set; }
        public string EContractBatch3rdID { get; set; }
        public string EContractBatchCode { get; set; }
        public string EContractFilePreview { get; set; }
        public string EContractImagePreview { get; set; }

        /// <summary>
        ///     Original pdf file
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        ///     Original images
        /// </summary>
        public string ListImagePreviewUrl { get; set; }

        public long SignExpireDateTime { get; set; }
        public string SignatureURL { get; set; }
        public string LastReason { get; set; }
        public string Status { get; set; }

        public bool IsFinish { get; set; }
        public bool IsDelete { get; set; }

        private DateTime? ExpireDateTime;

        [NotMapped]
        public DateTime SignExpireAtDate
        {
            get
            {
                if (ExpireDateTime.HasValue == false)
                {
                    ExpireDateTime = SignExpireDateTime.ToString().ToDateTime(PatternEnum.DateTime);
                }

                return ExpireDateTime.Value;
            }
        }

        public long DateTimeCreate { get; set; }
        public long DateTimeModify { get; set; }
        public string PlasticType { get; set; }
        public string LoanType { get; set; }
        public string InsuranceCompanyCode { get; set; }
        public bool IsDisbursement()
        {
            return LoanType == LoanTypeEnum.FASMO06_DISBURSEMENT;
        }
    }
}