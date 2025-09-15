using Plugins.CustomerAppGateway.Tables;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(PortalModuleTable.TableInsuranceContract)]
    public class InsuranceContractData
    {
        /// <summary>
        /// Id thông tin bảo hiểm
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; }
        /// <summary>
        /// CCCD/CMND/HC
        /// </summary>
        public string IdentityNumber { get; set; }
        /// <summary>
        /// Ngày sinh
        /// </summary>
        public string DateOfBirth { get; set; }
        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// Địa chỉ thường trú
        /// </summary>
        public string PermanentAddress { get; set; }
        /// <summary>
        /// Link file PDF 
        /// </summary>
        public string PdfPath { get; set; }
        /// <summary>
        /// Đã ký ?
        /// </summary>
        public bool IsSigned { get; set; }
        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime? CreatedAt { get; set; }
        /// <summary>
        /// Ngày sửa
        /// </summary>
        public DateTime? ModifiedAt { get; set; }
        /// <summary>
        /// Link file PDF upload
        /// </summary>
        public string PdfPathUpload { get; set; }
        /// <summary>
        /// Link Request Sign for app
        /// </summary>
        public string LinkRequestSign { get; set; }
        /// <summary>
        /// AccountNumber
        /// </summary>
        public string AgreementNo { get; set; }
    }
}
