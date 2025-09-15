using ServiceGateway.Library.Extension;

namespace ServiceGateway.Core.Models
{
    public class ProfileData : CacheData
    {
        public InsensitiveList Permissions { get; set; } = new InsensitiveList();


        public void AddPermission(string functionName)
        {
            if (Permissions.Contains(functionName) == false)
            {
                Permissions.Add(functionName);
            }
        }

        public bool IsAllowAccess(string functionName)
        {
            return Permissions.Contains(functionName);
        }
    }
}