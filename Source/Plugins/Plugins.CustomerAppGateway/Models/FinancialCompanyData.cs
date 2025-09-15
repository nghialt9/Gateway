using Plugins.CustomerAppGateway.Tables;
using ServiceGateway.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableFinancialCompany)]
    public class FinancialCompanyData : CacheData
    {
        /// <summary>
        /// Id công ty tài chính
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Tên công ty
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// Tên ngân hàng
        /// </summary>
        public string BeneBankName { get; set; }
        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// Tên tài khoản (lấy thông tin từ api bản việt)
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// Nội dung
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// Mục đích giải ngân
        /// </summary>
        public string DisbursementPurposes { get; set; }

        public bool IsDisable { get; set; }

        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; }
    }
}
