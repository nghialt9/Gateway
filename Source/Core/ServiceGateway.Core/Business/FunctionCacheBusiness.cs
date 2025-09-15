using System.Collections.Generic;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Business
{
    public class FunctionCacheBusiness<T> : CacheMemoryBusiness<T> where T : FunctionData
    {
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            string applicationGUID = ApplicationSetting.Get(SettingEnum.ApplicationGUID);
            List<FunctionData> listFunctions = FunctionBusiness.QueryListFunctions(applicationGUID, null);
            foreach (FunctionData functionInfo in listFunctions)
            {
                string functionName = functionInfo.FunctionName.Trim();
                if (cacheDictionary.ContainsKey(functionName))
                {
                    continue;
                }

                string functionID = functionInfo.FunctionID;
                functionInfo.Fields = FieldBusiness.QueryListFields(functionID);
                cacheDictionary.TryAdd(functionName, functionInfo);
            }
        }
    }
}