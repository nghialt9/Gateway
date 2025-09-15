using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using ServiceGateway.Library.Global;

namespace Plugins.CRMGateway.Functions
{
    public class CRMGetDataByKeyFunction : MasterFunction
    {
        public override void Execute()
        {
            string tableName = GetFieldValue(PluginFieldEnum.TableName);
            string keyValue = GetFieldValue(PluginFieldEnum.KeyValue);

            if (FunctionBase.IsNullOrWhiteSpace(tableName)
                || FunctionBase.IsNullOrWhiteSpace(keyValue))
            {
                Description = "Vui lòng nhập đầy đủ thông tin";
                return;
            }

            bool result = CRMBusiness.GetDataByKey(tableName, keyValue, out dynamic data);

            if (result == false)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }

            Content = data;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
