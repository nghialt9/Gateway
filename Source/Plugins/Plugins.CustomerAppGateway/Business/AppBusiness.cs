using System;
using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Business
{
    public class AppBusiness
    {
        private static readonly Version AndroidVersion;
        private static readonly Version IOSVersion;

        private static readonly bool IsForceUpdate = PluginSetting.Get<bool>(PluginSettingEnum.IsForceUpdate);
        private static readonly bool IsUnderMaintenance = PluginSetting.Get<bool>(PluginSettingEnum.IsUnderMaintenance);

        private static readonly string MessageMaintenance = PluginSetting.Get(PluginSettingEnum.MessageMaintenance);
        private static readonly string MessageForceUpdate = PluginSetting.Get(PluginSettingEnum.MessageForceUpdate);

        private static readonly string TermURL = PluginSetting.Get(PluginSettingEnum.AppURLTerms);
        private static readonly string ConditionURL = PluginSetting.Get(PluginSettingEnum.AppURLConditions);

        public static readonly string EContractTermsAndConditionsUrl = 
            PluginSetting.Get(PluginSettingEnum.EContractTermsAndConditionsUrl);

        static AppBusiness()
        {
            AndroidVersion = new Version(PluginSetting.Get(PluginSettingEnum.AppAndroidVersion));
            IOSVersion = new Version(PluginSetting.Get(PluginSettingEnum.AppIOSVersion));
        }

        public static AppData GetAppInfo(string version, string platform)
        {
            Version appVersion = new Version(version);
            Version serverVersion = platform == PlatformEnum.Android ? AndroidVersion : IOSVersion;
            bool isForceUpdate = IsForceUpdate && appVersion.CompareTo(serverVersion) < 0;

            AppData appData = new AppData();

            Dictionary<string, object> application = new Dictionary<string, object>();
            appData.Application = application;
            application.Add("Version", serverVersion.ToString());
            application.Add("IsForceUpdate", isForceUpdate);
            application.Add("IsUnderMaintenance", IsUnderMaintenance);
            application.Add("MessageMaintenance", MessageMaintenance);
            application.Add("MessageForceUpdate", MessageForceUpdate);

            object cities = GeneralBusiness.GetCities();
            appData.Locations = FunctionBase.Deserialize<List<CityData>>(FunctionBase.Serialize(cities));

            // FAQs
            Dictionary<string, List<FAQData>> faqs = new Dictionary<string, List<FAQData>>();
            faqs.Add(nameof(FAQEnum.HowToRegister), FAQBusiness.GetByType(FAQEnum.HowToRegister));
            faqs.Add(nameof(FAQEnum.HowToUse), FAQBusiness.GetByType(FAQEnum.HowToUse));
            appData.FAQs = faqs;

            // Survey Questions
            appData.Surveys = SurveyBusiness.GetSurveyLink();

            // Flash Sales
            appData.FlashSales = NotificationBusiness.GetFlashSales();

            // Notifications
            Dictionary<string, object> notifications = new Dictionary<string, object>();
            notifications.Add("Topic", PluginSetting.Get(PluginSettingEnum.NotificationTopic));
            appData.Notifications = notifications;

            // Links
            Dictionary<string, string> links = new Dictionary<string, string>();
            links.Add(nameof(TermURL), TermURL);
            links.Add(nameof(ConditionURL), ConditionURL);
            appData.Links = links;

            // MGM
            Dictionary<string, object> mgmInfo = new Dictionary<string, object>();
            mgmInfo.Add("NotificationType", PluginSetting.Get(PluginSettingEnum.MGMNotificationType));
            mgmInfo.Add("NotificationID", PluginSetting.Get(PluginSettingEnum.MGMNotificationID));

            int maxRecordsPerRequest = PluginSetting.Get<int>(PluginSettingEnum.MGMMaxRecordsPerRequest);
            if (maxRecordsPerRequest <= 0)
            {
                maxRecordsPerRequest = 5;
            }

            Dictionary<string, object> mgmContent = new Dictionary<string, object>();
            mgmContent.Add("Bank", MGMBusiness.CommissionBank);
            mgmContent.Add("Post", MGMBusiness.CommissionPost);
            mgmContent.Add("Codes", MGMBusiness.Codes);
            mgmContent.Add("Relationships", MGMBusiness.Relationships);
            mgmContent.Add("Info", mgmInfo);
            mgmContent.Add("MaxRecordsPerRequest", maxRecordsPerRequest);
            appData.MGM = mgmContent;

            // Amazon S3
            Dictionary<string, object> amazon = new Dictionary<string, object>();
            amazon.Add("PoolID", AmazonBusiness.PoolID);
            amazon.Add("BucketName", AmazonBusiness.BucketName);
            amazon.Add("FolderName", AmazonBusiness.FolderName);
            appData.Amazon = amazon;

            // EContract
            Dictionary<string, object> econtract = new Dictionary<string, object>();
            econtract.Add("TermsAndConditionsUrl", EContractTermsAndConditionsUrl);
            appData.EContract = econtract;

            // Payment Configs
            bool isEnablePayment = PluginSetting.Get<bool>(PluginSettingEnum.IsEnablePayment);
            int minAmount = PluginSetting.Get<int>(PluginSettingEnum.VNPayMinAmount);
            int feeAmount = PluginSetting.Get<int>(PluginSettingEnum.VNPayFeeAmount);
            int limitTransactions = PluginSetting.Get<int>(PluginSettingEnum.VNPayLimitTransactions);
            string terminalCode = PluginSetting.Get(PluginSettingEnum.VNPayAppTerminalCode);

            Dictionary<string, object> terminals = new Dictionary<string, object>();
            terminals.Add("APP", terminalCode);

            Dictionary<string, object> vnPay = new Dictionary<string, object>();
            vnPay.Add("Banks", GeneralBusiness.GetBanks());
            vnPay.Add("Codes", GeneralBusiness.GetVNPayCodes());
            vnPay.Add("Terminals", terminals);
            vnPay.Add("MinAmount", minAmount);
            vnPay.Add("FeeAmount", feeAmount);
            vnPay.Add("LimitTransactions", limitTransactions);

            minAmount = PluginSetting.Get<int>(PluginSettingEnum.EPayMinAmount);
            feeAmount = PluginSetting.Get<int>(PluginSettingEnum.EPayFeeAmount);
            limitTransactions = PluginSetting.Get<int>(PluginSettingEnum.EPayLimitTransactions);

            Dictionary<string, object> ePay = new Dictionary<string, object>();
            ePay.Add("MinAmount", minAmount);
            ePay.Add("FeeAmount", feeAmount);
            ePay.Add("LimitTransactions", limitTransactions);

            Dictionary<string, object> paymentConfig = new Dictionary<string, object>();
            paymentConfig.Add("IsEnablePayment", isEnablePayment);
            paymentConfig.Add("VNPAY", vnPay);
            paymentConfig.Add("EPAY", ePay);
            appData.Payment = paymentConfig;

            bool isEnableMGM = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableTestFeature);
            bool isEnableVideoCall = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableVideoCall);
            bool isEnableCameraFrame = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableCameraFrame);

            Dictionary<string, object> features = new Dictionary<string, object>();
            features.Add("IsEnableVideoCall", isEnableVideoCall);
            features.Add("IsEnableCameraFrame", isEnableCameraFrame);
            features.Add("IsEnableMGM", isEnableMGM);
            features.Add("IsEnablePayment", isEnablePayment);
            appData.Features = features;

            appData.IsEnableMGM = isEnableMGM;

            //NFC Configs
            bool isEnableNFC = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableNFC);
            int nfcMaxAttemptTap = PluginSetting.Get<int>(PluginSettingEnum.NFCMaxAttemptTap);
            Dictionary<string, object> nfcConfig = new Dictionary<string, object>();
            nfcConfig.Add("IsEnableNFC", isEnableNFC);
            nfcConfig.Add("NFCMaxAttemptTap", nfcMaxAttemptTap);
            appData.NFC = nfcConfig;

            return appData;
        }
    }
}