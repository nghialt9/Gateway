using System.Data;

using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    internal static class ProfileBusiness
    {
        public static DataTable QueryListProfiles(string applicationGUID)
        {
            return new ProfileProvider().QueryListProfiles(applicationGUID);
        }
    }
}