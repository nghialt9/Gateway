using Plugins.CustomerAppGateway.Enum;
using System;

namespace Plugins.CustomerAppGateway.Models
{
    public class ECOMCardData
    {
        public string CardID { get; set; }
        public string CardNumber{ get; set; }
        public int MemNumber { get; set; }

        /// <summary> 
        /// true: Ecom On, false: Ecom Off
        /// </summary>
        public bool EcomStatus { get; set; }
        public string AccountNumber { get; set; }
        public bool AccountStatus { get; set; }
        public string CardStatus { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive => CardStatus == ECOMEnum.ValidCard && AccountStatus && ExpirationDate >= DateTime.Now;
    }
}