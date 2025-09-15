using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Log.Controllers;
using System;
using System.Data.Entity;
using System.Linq;

namespace Plugins.ScheduleGateway.Providers
{
    public class GeneralContext : DataContext
    {
        private GeneralContext() : base(ConnectionEnum.General, DataProviderEnum.SqlServer)
        {
            this.Database.CommandTimeout = 300;
        }

        private static readonly string ScriptGetCMFPostFeeConfig = @"
                Select * from [General].[dbo].[CMFPostFeeConfig] 
                where 1 = 1
                and Type = @type
                ";

        public DbSet<CMFPostFeeConfig> CMFConfig { get; set; }


        public static CMFPostFeeConfig GetCMFConfig(string type)
        {
            try
            {
                using (GeneralContext context = new GeneralContext())
                {
                    var typeParam = new System.Data.SqlClient.SqlParameter("@type", type);

                    return context.Database.SqlQuery<CMFPostFeeConfig>(ScriptGetCMFPostFeeConfig, typeParam).FirstOrDefault();

                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Get Config From CMFPostFee error:" + exception);
                return null;
            }
        }

    }
}
