using System;
using System.Text;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Services
{
    /// <inheritdoc />
    /// <summary>
    /// Service use to maintains data cached.
    /// </summary>
    internal class InternalCacheService : MasterService
    {
        /// <summary>
        /// The cache service URL.
        /// </summary>
        private static readonly string ServiceUrl = ApplicationSetting.Get(SettingEnum.CacheServiceURL);

        private static readonly string ServiceBasicAuthentication;
        private static readonly string ServiceSignatureSalt;


        static InternalCacheService()
        {
            string userName = ApplicationSetting.Get(SettingEnum.CacheServiceUserName);
            string password = ApplicationSetting.Get(SettingEnum.CacheServicePassword);
            string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{userName}:{password}"));
            ServiceBasicAuthentication = $"Basic {credentials}";
            ServiceSignatureSalt = ApplicationSetting.Get(SettingEnum.CacheServiceSignatureSalt);
        }


        /// <inheritdoc />
        public InternalCacheService(string requestID) : base(requestID)
        {
            BasicAuthentication = ServiceBasicAuthentication;
            SignatureSalt = ServiceSignatureSalt;
        }


        public bool ReloadCache(RequestData requestInfo)
        {
            return Post(requestInfo);
        }


        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <param name="requestInfo">The request to post.</param>
        /// <returns>The status of post request.</returns>
        private bool Post(RequestData requestInfo)
        {
            Sign(requestInfo.Data);

            string content = FunctionBase.Serialize(requestInfo);
            return Post(ServiceUrl, content, out ResponseData responseInfo)
                && responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}