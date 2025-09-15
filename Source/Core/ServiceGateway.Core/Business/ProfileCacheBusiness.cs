using System.Data;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Business
{
    public class ProfileCacheBusiness<T> : CacheMemoryBusiness<T> where T : ProfileData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            string applicationGUID = ApplicationSetting.Get(SettingEnum.ApplicationGUID);
            foreach (DataRow item in ProfileBusiness.QueryListProfiles(applicationGUID).Rows)
            {
                string profileID = item[ProfileTable.ProfileID].ToString();
                string functionName = item[ProfileTable.FunctionName].ToString();

                ProfileData profileInfo;
                if (cacheDictionary.ContainsKey(profileID))
                {
                    profileInfo = cacheDictionary[profileID] as ProfileData;
                }
                else
                {
                    profileInfo = new ProfileData();
                    cacheDictionary.TryAdd(profileID, profileInfo);
                }
                profileInfo?.AddPermission(functionName);
            }
        }
    }
}