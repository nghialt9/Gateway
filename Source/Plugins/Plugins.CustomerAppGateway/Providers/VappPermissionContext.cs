using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Providers
{
    class VappPermissionContext : PluginContext
    {

        private static string ScriptCheckExistPermission = @"SELECT COUNT(Id)
                        FROM CUS_Vapp_PermissionConfig With(NoLock)
                        WHERE AcceptType = @AcceptType";

        private static string ScriptVappPermissionGetAllDataConfig = @"SELECT Id
                        ,AcceptType
                        ,Title
                        ,TermConditionContent
                        FROM CUS_Vapp_PermissionConfig With(NoLock)
                        order by ModifiredAt desc";
       
        private static string ScriptVappPermissionGetStatus = @"SELECT
                        t.Status
                        FROM CUS_Vapp_PermissionChecked t With(NoLock)
                        where t.AcceptType = @AcceptType
                        and t.PhoneNumber = @PhoneNumber
                        order by ModifiredAt desc";

        private static string ScriptVappPermissionUpdateStatus = @"
                        DECLARE @status INT,
                        @Id INT,
                        @Checked INT
                        SET @Checked = @IsChecked
                        SET @status = -1  
                        SET @Id = -1 
                        SELECT  
                        TOP(1)
                        @Id = t.Id,
                        @status = t.Status 
                        FROM 
                        CUS_Vapp_PermissionChecked t WITH (nolock) 
                        WHERE 1=1
                        AND t.AcceptType = @AcceptType
                        AND t.PhoneNumber = @PhoneNumber
                        ORDER BY t.ModifiredAt DESC

                        IF @status != @Checked 
                        BEGIN
                        INSERT
                        INTO CUS_Vapp_PermissionChecked (PhoneNumber, AcceptType, Status, CreateAt, ModifiredAt, Channel) 
                        VALUES (@PhoneNumber, @AcceptType, @Checked, GETDATE(), GETDATE(), @Channel) 
                        END
                        ";

        public static List<VappPermissionConfigData> VappPermissionGetAllDataConfig()
        {
            List<VappPermissionConfigData> result;
            using (DataContext context = new DataContext(ConnectionEnum.General))
            {
                result = context.Database
                    .SqlQuery<VappPermissionConfigData>(ScriptVappPermissionGetAllDataConfig)
                    .ToList();
            }
            return result;
        }
        public static bool VappPermissionGetStatus(string phoneNumber,string AcceptType)
        {
            bool result = false;
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("AcceptType", AcceptType));
            parameters.Add(new SqlParameter("PhoneNumber", phoneNumber));
            using (VappPermissionContext context = new VappPermissionContext())
            {
                int status = context.Database
                    .SqlQuery<int>(ScriptVappPermissionGetStatus, parameters.ToArray())
                    .FirstOrDefault();
                result = status == 1;
            }
            return result;
        }
        public static bool VappPermissionUpdateStatus(string phoneNumber, string AcceptType, bool isChecked, string channel)
        {
            //Default is VAPP, Website is optional
            if (FunctionBase.IsNullOrWhiteSpace(channel))
            {
                channel = "VAPP";
            }
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("AcceptType", AcceptType));
            parameters.Add(new SqlParameter("PhoneNumber", phoneNumber));
            parameters.Add(new SqlParameter("Channel", channel));
            parameters.Add(new SqlParameter("IsChecked", isChecked ? 1 : 0));

            using (VappPermissionContext context = new VappPermissionContext())
            {
                context.Database.ExecuteSqlCommand(ScriptVappPermissionUpdateStatus, parameters.ToArray());
            }
            return true;
        }
        public static bool VappPermissionExist(string AcceptType)
        {
            bool result = false;
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("AcceptType", AcceptType));
            using (DataContext context = new DataContext(ConnectionEnum.General))
            {
                int count = context.Database
                    .SqlQuery<int>(ScriptCheckExistPermission, parameters.ToArray())
                    .FirstOrDefault();
                result = count > 0;
            }
            return result;
        }
    }
}
