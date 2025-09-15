namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerAccountRequestData
    {
        /// <summary>PhoneNumber as UserName</summary>
        public string UserName { get; set; }

        public string FullName { get; set; }

        public string IdentityNumber { get; set; }

        public string CardLastNumber { get; set; }

        public bool IsHasCard { get; set; }
    }
}