using Plugins.ScheduleGateway.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Plugins.ScheduleGateway.Services
{
    public class AdjustService : MasterService
    {
        private static readonly string AdjustApprovedTransactionURL;
        private static readonly string AdjustApprovedApplicationURL;
        private static readonly string AdjustActivationURL;

        static AdjustService()
        {
            AdjustApprovedTransactionURL = PluginSetting.Get(PluginSettingEnum.AdjustApprovedTransactionURL);
            AdjustApprovedApplicationURL = PluginSetting.Get(PluginSettingEnum.AdjustApprovedApplicationURL);
            AdjustActivationURL = PluginSetting.Get(PluginSettingEnum.AdjustActivationURL);
        }

        public AdjustService() : base(FunctionBase.GetGUID())
        {
        }

        public string SendTransaction(string phoneNumber, string adjustADID, string googleADID, string appleADID, string appleADIDBackup)
        {
            string url = AdjustApprovedTransactionURL;
            string parameteres = "{\"maskUserID\":\"" + "******" + phoneNumber.Substring(6) + "\",\"hashUserID\":\"" + GenerateSignature(phoneNumber) + "\"}";
            url = url.Replace("@Parameters", parameteres);
            url = url.Replace("@AdjustADID", adjustADID);
            url = url.Replace("@GoogleADID", googleADID);
            url = url.Replace("@AppleADIDMain", appleADID);
            url = url.Replace("@AppleADIDBackup", appleADIDBackup);
            return Get(url);
        }

        public string SendApplication(string phoneNumber, string adjustADID, string googleADID, string appleADID, string appleADIDBackup)
        {
            string url = AdjustApprovedApplicationURL;
            string parameteres = "{\"maskUserID\":\"" + "******" + phoneNumber.Substring(6) + "\",\"hashUserID\":\"" + GenerateSignature(phoneNumber) + "\"}";
            url = url.Replace("@Parameters", parameteres);
            url = url.Replace("@AdjustADID", adjustADID);
            url = url.Replace("@GoogleADID", googleADID);
            url = url.Replace("@AppleADIDMain", appleADID);
            url = url.Replace("@AppleADIDBackup", appleADIDBackup);
            return Get(url);
        }

        public string SendActivation(string phoneNumber, string adjustADID, string googleADID, string appleADID, string appleADIDBackup)
        {
            string url = AdjustActivationURL;
            string parameteres = "{\"maskUserID\":\"" + "******" + phoneNumber.Substring(6) + "\",\"hashUserID\":\"" + GenerateSignature(phoneNumber) + "\"}";
            url = url.Replace("@Parameters", parameteres);
            url = url.Replace("@AdjustADID", adjustADID);
            url = url.Replace("@GoogleADID", googleADID);
            url = url.Replace("@AppleADIDMain", appleADID);
            url = url.Replace("@AppleADIDBackup", appleADIDBackup);
            return Get(url);
        }

        private string GenerateSignature(string data)
        {
            byte[] inputData = Encoding.UTF8.GetBytes(data);
            HashAlgorithm hash = new SHA1CryptoServiceProvider();

            byte[] signData = hash.ComputeHash(inputData);
            return ByteArrayToHex(signData);
        }

        private string ByteArrayToHex(byte[] ba)
        {
            StringBuilder h = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                h.AppendFormat("{0:x2}", b);
            return h.ToString().ToUpper();
        }
    }
}
