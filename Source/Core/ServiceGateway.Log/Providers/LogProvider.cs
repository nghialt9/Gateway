using System.Data;
using System.Text;

using LunarSoft.Library.Sql;

using ServiceGateway.Log.Models;
using ServiceGateway.Log.Tables;

namespace ServiceGateway.Log.Providers
{
    public class LogProvider
    {
        private const int DefaultTimeout = 10;
        protected readonly SqlServerConnector Connector;

        public LogProvider(string connectionString, int commandTimeout = DefaultTimeout)
        {
            Connector = new SqlServerConnector(connectionString, commandTimeout);
        }

        private const string ScriptInsertLog = @"
            Insert Into [dbo].[RequestLogs] (
                [MerchantID]
               ,[ChannelID]
               ,[ClientUserName]
               ,[ChainKey]
               ,[ChainValue]
               ,[FunctionName]
               ,[RequestID]
               ,[RequestDateTime]
               ,[ResponseCode]
               ,[ResponseDateTime]
               ,[ResponseDescription]
               ,[ResponseTime]
               ,[TotalTime]
               ,[IsHasError]
               ,[DateTimeCreate]
            )            
            Select
                [MerchantID]            = @MerchantID,
                [ChannelID]             = @ChannelID,
                [ClientUserName]        = @ClientUserName,
                [ChainKey]              = @ChainKey,
                [ChainValue]            = @ChainValue,
                [FunctionName]          = @FunctionName,
                [RequestID]             = @RequestID,
                [RequestDateTime]       = @RequestDateTime,
                [ResponseCode]          = @ResponseCode,
                [ResponseDateTime]      = @ResponseDateTime,
                [ResponseDescription]   = @ResponseDescription,
                [ResponseTime]          = @ResponseTime,
                [TotalTime]             = @TotalTime,
                [IsHasError]            = @IsHasError,
                [DateTimeCreate]        = @DateTimeCreate;

            Declare @LogID As BigInt = @@Identity;
            {0}
        ";

        private const string ScriptInsertLogItem = @"
            Execute dbo.Log_SP_InsertLogItem
                @LogID          = @LogID,
                @RequestID      = @RequestID,
	            @LogType        = '{0}',
	            @LogMessage     = N'{1}',
	            @LogContent     = N'{2}',
	            @ContentType    = '{3}',
                @TimeCreate     = '{4}';
        ";

        public bool InsertLogRequest(RequestLogData log)
        {
            Connector.AddParameter(RequestLogTable.MerchantID, SqlDbType.Int, log.MerchantID);
            Connector.AddParameter(RequestLogTable.ChannelID, SqlDbType.Int, log.ChannelID);
            Connector.AddParameter(RequestLogTable.ClientUserName, SqlDbType.VarChar, log.ClientUserName);
            Connector.AddParameter(RequestLogTable.ChainKey, SqlDbType.VarChar, log.ChainKey);
            Connector.AddParameter(RequestLogTable.ChainValue, SqlDbType.VarChar, log.ChainValue);
            Connector.AddParameter(RequestLogTable.FunctionName, SqlDbType.VarChar, log.FunctionName);
            Connector.AddParameter(RequestLogTable.RequestID, SqlDbType.VarChar, log.RequestID);
            Connector.AddParameter(RequestLogTable.RequestDateTime, SqlDbType.BigInt, log.RequestDateTime);
            Connector.AddParameter(RequestLogTable.ResponseCode, SqlDbType.VarChar, log.ResponseCode);
            Connector.AddParameter(RequestLogTable.ResponseDescription, SqlDbType.NVarChar, log.ResponseDescription);
            Connector.AddParameter(RequestLogTable.ResponseDateTime, SqlDbType.BigInt, log.ResponseDateTime);
            Connector.AddParameter(RequestLogTable.ResponseTime, SqlDbType.Float, log.ResponseTime);
            Connector.AddParameter(RequestLogTable.TotalTime, SqlDbType.Float, log.TotalTime);
            Connector.AddParameter(RequestLogTable.IsHasError, SqlDbType.Bit, log.IsHasError);
            Connector.AddParameter(RequestLogTable.DateTimeCreate, SqlDbType.BigInt, log.DateTimeCreate);

            StringBuilder scripts = new StringBuilder();
            foreach (RequestLogItemData item in log.Items)
            {
                string sql = string.Format(ScriptInsertLogItem,
                    item.LogType,
                    item.LogMessage,
                    (item.LogContent + string.Empty).Replace("'", "''"),
                    item.ContentType,
                    item.TimeCreate);

                scripts.AppendLine(sql);
            }

            string script = string.Format(ScriptInsertLog, scripts);
            Connector.ExecuteSql(script);
            return true;
        }
    }
}