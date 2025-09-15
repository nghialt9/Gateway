namespace ServiceGateway.Core.Models
{
    public class ApplicationData
    {
        public int ApplicationID { get; set; }
        public string ApplicationName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SignMethod { get; set; }
        public string KeySign { get; set; }
    }
}