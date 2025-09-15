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
    [Table(GeneralTable.TableBusinessCustomerType)]
    public class BusinessCustomerTypeData : CacheData
    {
        /// <summary>
        /// Id sản phẩm vay
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Mã sản phẩm vay
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// Tên Sản phẩm vay
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Diễn giải sản phẩm vay
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// Luồng Famo thường hoặc 06
        /// </summary>
        public bool IsFasmoNormal { get; set; }
        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; }
        /// <summary>
        /// Ẩn hiện
        /// </summary>
        public bool IsDisable { get; set; }
    }
}
