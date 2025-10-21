using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Plugins.ScheduleGateway.Business
{
    public static class PostFeeTTSBusiness
    {
        public static int QuantityImport = 0;
        public static long QuantityBatchFile = 0;

        public static bool SyncFeeTTS(string requestID, out string rants)
        {
            byte rant = 1;
            List<byte> failed = new List<byte>();
            bool allOK = true;

            while (true)
            {
                List<TTSPostFeeData> accountChangDatas = NotificationBusiness.GetPostFeeTTSData(requestID, rant);

                if (accountChangDatas == null || accountChangDatas.Count == 0)
                    break;

                bool result = NotificationBusiness.InsertPostFeeTTS(accountChangDatas, QuantityImport);

                if (result == false)
                {
                    failed.Add(rant);
                }

                allOK &= result;

                rant++;
            }

            rants = string.Join(",", failed);

            if (allOK)
            {
                _ = Task.Run(() =>
                {
                    try { PostFeeToCMS(); }
                    catch (Exception ex) { LogController.LogError(ex); }
                });
            }


            return allOK;
        }

        public static bool SyncFeeTTS(string requestID, string param, out string rants)
        {
            rants = string.Empty;
            string[] arrRants = param.Split(',');
            List<byte> failed = new List<byte>();
            bool allOK = true;

            foreach (string rant in arrRants)
            {
                byte num = byte.Parse(rant);
                List<TTSPostFeeData> accountChangDatas = NotificationBusiness.GetPostFeeTTSData(requestID, num);

                if (accountChangDatas == null || accountChangDatas.Count == 0)
                {
                    failed.Add(num);
                    allOK &= false;
                    continue;
                }

                bool result = NotificationBusiness.InsertPostFeeTTS(accountChangDatas, QuantityImport);

                if (result == false)
                {
                    failed.Add(num);
                }

                allOK &= result;
            }

            rants = string.Join(",", failed);

            if (allOK)
            {
                _ = Task.Run(() =>
                {
                    try { PostFeeToCMS(); }
                    catch (Exception ex) { LogController.LogError(ex); }
                });
            }

            return allOK;
        }

        private static void PostFeeToCMS()
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.Data = FunctionBase.Serialize(new { TotalRecords = QuantityBatchFile });
            requestInfo.Function = FunctionAPIEnum.CMSPostFeeTTS;

            CoreBusiness.Execute(requestInfo);
        }
    }
}
