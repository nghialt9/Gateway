using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;

namespace Plugins.ScheduleGateway.Business
{
    public static class PostFeeSMSBusiness
    {
        public static bool IsBatchFile = false;
        public static long TotalRecords = 0;

        public static bool ProcessPostFeeSMS(long totalRecord)
        {
            List<PostFeeSMSData> postFeeSMSDatas = GetPostFeeSMSData();

            if(postFeeSMSDatas == null || postFeeSMSDatas.Count == 0)
            {
                return false;
            }

            LogController.LogInfo($"Total data post fee get from func: {postFeeSMSDatas.Count}");

            List<PostFeeSMSData> postFeeSMSs = postFeeSMSDatas.FindAll(p =>
                    p.NEXT_INVOICE_DATE.HasValue
                    && p.NEXT_INVOICE_DATE.Value.AddDays(-1).ToString(PatternEnum.Date) == DateTime.Now.ToString(PatternEnum.Date)
                    && p.DAILY_TAD > 0
                    && IsPostFee(p.PHONE_NUMBER, p.INVOICE_DATE)
                    );

            LogController.LogInfo($"Total data post fee ok: {postFeeSMSs.Count}");

            if (postFeeSMSs != null && postFeeSMSs.Count > 0)
            {
                List<PostFeeSMSData> listStorage = new List<PostFeeSMSData>();

                for (int i = 0; i < postFeeSMSs.Count; i++)
                {
                    PostFeeSMSData postFeeSMS = postFeeSMSs[i];
                    listStorage.Add(postFeeSMS);

                    if ((i + 1) % totalRecord == 0)
                    {
                        List<PostFeeSMSData> data = listStorage;
                        if(PaymentContext.InsertDataToSMSPostFee(data) == false)
                        {
                            PaymentContext.DeleteDataFromSMSPostFee();

                            return false;
                        }

                        listStorage.Clear();
                    }
                }

                if (listStorage.Count > 0)
                {
                    List<PostFeeSMSData> data = listStorage;
                    if (PaymentContext.InsertDataToSMSPostFee(data) == false)
                    {
                        PaymentContext.DeleteDataFromSMSPostFee();

                        return false;
                    }
                }

                PostFeeToCMS();
            }

            return true;
        }

        public static List<PostFeeSMSData> GetPostFeeSMSData()
        {
            return F1ApplicationContext.GetPostFeeSMSData();
        }

        private static bool IsPostFee(string phoneNumber, DateTime? invoiceDate)
        {
            ProfileData profileData = UserAccountContext.GetSMSData(phoneNumber);

            if (profileData == null) return false;
            
            return profileData.IsSMS ||
                        (profileData.IsSMS == false &&
                            (invoiceDate == null ||
                                FunctionBase.ConvertToInteger(profileData.DateTimeModify.ToString(PatternEnum.Date)) >= FunctionBase.ConvertToInteger(invoiceDate.Value.ToString(PatternEnum.Date))));
        }

        private static void PostFeeToCMS()
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.Data = FunctionBase.Serialize(new { IsBatchFile, TotalRecords });
            requestInfo.Function = FunctionAPIEnum.CMSPostFeeSMS;

            CoreBusiness.Execute(requestInfo);
        }
    }
}
