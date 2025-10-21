using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Models;
using System.Collections.Generic;
using System.Linq;

namespace Plugins.ScheduleGateway.Business
{
    public static class PostFeeCMFLoyaltyBusiness
    {
        public static bool IsBatchFile = false;
        public static long TotalRecords = 0;
        public static double Percent = 0;

        public static bool ProcessPostFeeCMFLoyalty(long totalRecord)
        {
            List<CMFFeeData> postFeeCMFDatas = GetPostFeeCMFData(ScheduleEnum.PostFeeCMFLoyalty);
            LogController.LogInfo($"Total data post fee loyalty get from func: {postFeeCMFDatas.Count}");

            if (postFeeCMFDatas.Count == 0)
            {
                return false;
            }

            LogController.LogInfo($"Total data post fee loyalty ok: {postFeeCMFDatas.Count}");

            if (postFeeCMFDatas.Count > 0)
            {
                List<CMFFeeData> listStorage = new List<CMFFeeData>();

                for (int i = 0; i < postFeeCMFDatas.Count; i++)
                {
                    CMFFeeData postFeeCMF = postFeeCMFDatas[i];
                    listStorage.Add(postFeeCMF);

                    if ((i + 1) % totalRecord == 0)
                    {
                        List<CMFFeeData> data = listStorage;
                        if(PaymentContext.InsertDataToCMFPostFee(data) == false)
                        {
                            PaymentContext.DeleteDataFromCMFPostFee();

                            return false;
                        }

                        listStorage.Clear();
                    }
                }

                if (listStorage.Count > 0)
                {
                    List<CMFFeeData> data = listStorage;
                    if (PaymentContext.InsertDataToCMFPostFee(data) == false)
                    {
                        PaymentContext.DeleteDataFromCMFPostFee();

                        return false;
                    }
                }

                PostFeeToCMS();
            }

            return true;
        }

        public static List<CMFFeeData> GetPostFeeCMFData(string type)
        {
            CMFPostFeeConfig cmfConfig = GetPostFeeCMFConfig(type) ?? new CMFPostFeeConfig();

            string[] productIdList = cmfConfig.ProductIdList.Split(',');
            return F1ApplicationContext.GetCMFFeeData(cmfConfig.ProductCondition, productIdList.ToList(), true);
        }

        public static CMFPostFeeConfig GetPostFeeCMFConfig(string type)
        {
            return GeneralContext.GetCMFConfig(type);
        }

        private static void PostFeeToCMS()
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.Data = FunctionBase.Serialize(new { IsBatchFile, TotalRecords ,Percent});
            requestInfo.Function = FunctionAPIEnum.CMSPostFeeCMF;

            CoreBusiness.Execute(requestInfo);
        }
    }
}
