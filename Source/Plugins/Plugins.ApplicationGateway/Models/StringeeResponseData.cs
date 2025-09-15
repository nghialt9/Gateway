using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class StringeeResponseData
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "msg")]
        public string Mess { get; set; }
        
        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "r")]
        public string Reason { get; set; }

        public bool IsSuccess()
        {
            return Reason == "0" && 
                   Mess.ToLower() == "success";
        }
    }
}