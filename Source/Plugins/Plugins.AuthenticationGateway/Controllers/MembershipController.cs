using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Reflection;
using System.Web.Configuration;
using System.Web.Security;

using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Model.Enum;

using ConnectionEnum = Plugins.AuthenticationGateway.Enum.ConnectionEnum;

namespace Plugins.AuthenticationGateway.Controllers
{
    public class MembershipController : IAuthenticateController
    {
        private static readonly SqlMembershipProvider Membership;

        static MembershipController()
        {
            MethodInfo methodInfo = typeof(MachineKeySection)
                .GetMethod("GetApplicationConfig", BindingFlags.Static | BindingFlags.NonPublic);

            if (methodInfo == null)
            {
                throw new NullReferenceException();
            }

            MachineKeySection configSection = (MachineKeySection) methodInfo.Invoke(null, Array.Empty<object>());
            FieldInfo readOnlyField = typeof(ConfigurationElement)
                .GetField("_bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);

            if (readOnlyField == null)
            {
                throw new NullReferenceException();
            }

            // Initialize Machine Key
            readOnlyField.SetValue(configSection, false);
            configSection.ValidationKey = PluginSetting.Get(PluginSettingEnum.ValidationKey);
            configSection.DecryptionKey = PluginSetting.Get(PluginSettingEnum.DecryptionKey);
            configSection.Validation = MachineKeyValidation.SHA1;
            configSection.Decryption = "3DES";
            readOnlyField.SetValue(configSection, true);

            // Initialize Membership
            NameValueCollection collection = new NameValueCollection();
            collection.Add(
                MembershipEnum.ApplicationName,
                PluginSetting.Get(PluginSettingEnum.MembershipApplication));

            collection.Add(
                MembershipEnum.ConnectionString,
                PluginSetting.GetConnectionString(ConnectionEnum.Portal));

            collection.Add(
                MembershipEnum.EnablePasswordRetrieval,
                PluginSetting.Get(PluginSettingEnum.EnablePasswordRetrieval));

            collection.Add(
                MembershipEnum.RequiresUniqueEmail,
                PluginSetting.Get(PluginSettingEnum.RequiresUniqueEmail));

            collection.Add(
                MembershipEnum.MinRequiredPasswordLength,
                PluginSetting.Get(PluginSettingEnum.MinRequiredPasswordLength));

            collection.Add(
                MembershipEnum.MinRequiredNonAlphanumericCharacters,
                PluginSetting.Get(PluginSettingEnum.MinRequiredNonAlphanumericCharacters));

            collection.Add(
                MembershipEnum.PasswordFormat,
                PluginSetting.Get(PluginSettingEnum.PasswordFormat));

            collection.Add(
                MembershipEnum.RequiresQuestionAndAnswer,
                PluginSetting.Get(PluginSettingEnum.RequiresQuestionAndAnswer));

            Membership = new SqlMembershipProvider();
            Membership.Initialize(PluginSetting.Get(PluginSettingEnum.MembershipProvider), collection);
        }

        public bool ValidateUser(
            string requestID,
            string username,
            string password,
            out string responseCode,
            out string description)
        {
            if (IsLockedOut(username, out responseCode, out description))
            {
                return false;
            }

            bool result = Membership.ValidateUser(username, password);
            if (result == false)
            {
                responseCode = PluginResponseEnum.UserUnauthorized;
                description = PluginResponseEnum.GetDescription(responseCode);
            }

            return result;
        }

        public bool IsLockedOut(
            string username,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;

            // Try Get User Info
            MembershipUser userInfo = Membership.GetUser(username, false);
            if (userInfo == null)
            {
                responseCode = PluginResponseEnum.UserUnauthorized;
                description = PluginResponseEnum.GetDescription(responseCode);
                return true;
            }

            // Lock or Unlock
            bool isLockedOut = userInfo.IsLockedOut;
            if (isLockedOut &&
                DateTime.Now.Subtract(userInfo.LastLockoutDate).TotalMinutes >= Membership.PasswordAttemptWindow)
            {
                isLockedOut = Membership.UnlockUser(username);
            }

            if (isLockedOut)
            {
                responseCode = PluginResponseEnum.UserTemporaryLocked;
                description = PluginResponseEnum.GetDescription(responseCode);
            }

            return isLockedOut;
        }

        public bool ChangePassword(
            string requestID,
            string userName,
            string passwordOld,
            string passwordNew,
            string passwordConfirm,
            out string responseCode,
            out string description)
        {
            responseCode = ResponseEnum.NotImplemented;
            description = ResponseEnum.GetDescription(responseCode);

            return false;
        }

        public bool UpdatePassword(
            string requestID,
            string userName,
            string tokenCode,
            string passwordNew,
            string passwordConfirm,
            out string description,
            out string responseCode)
        {
            responseCode = ResponseEnum.NotImplemented;
            description = ResponseEnum.GetDescription(responseCode);

            return false;
        }

        public string GetUserNameByEmail(string email)
        {
            return Membership.GetUserNameByEmail(email);
        }

        public bool CreateUser(string username, string password, UserDepartmentData department)
        {
            // Convert Username to standard
            username = username.ToLower();

            Membership.CreateUser(
                username,
                password,
                username,
                null,
                null,
                true,
                Guid.NewGuid(),
                out MembershipCreateStatus status);

            return status == MembershipCreateStatus.Success &&
                   UserBusiness.CreateUser(username, department, LoginProviderEnum.DotNetNuke);
        }

        public bool UpdatePassword(string username, string password)
        {
            string oldPassword = Membership.GetPassword(username, null);
            return oldPassword == password || Membership.ChangePassword(username, oldPassword, password);
        }

        #region Old Code

        //public bool ChangePassword(
        //    string requestID,
        //    string userName,
        //    string passwordOld,
        //    string passwordNew,
        //    string passwordConfirm,
        //    out string responseCode,
        //    out string description)
        //{
        //    if (IsLockedOut(userName, out responseCode, out description))
        //    {
        //        return false;
        //    }

        //    const int keyLength = CryptographyBase.AesKeySizeEnum.Length192 / 8;
        //    string passwordCurrent = Membership.GetPassword(userName, null) + string.Empty;
        //    string passwordHash = CryptographyBase.Hash(passwordCurrent, requestID);
        //    string passwordKey = FunctionBase.ConvertToBase64String(
        //        passwordCurrent
        //            .PadRight(keyLength, ' ')
        //            .Substring(0, keyLength));
        //    passwordNew = CryptographyBase.DecryptSymmetric(passwordKey, passwordNew);
        //    string passwordNewHash = CryptographyBase.Hash(passwordNew, requestID);


        //    if (string.Equals(passwordHash, passwordOld) &&
        //        string.Equals(passwordNewHash, passwordConfirm) &&
        //        Membership.ChangePassword(userName, passwordCurrent, passwordNew))
        //    {
        //        UserBusiness.ClearUserUpdatePassword(userName, LoginProviderEnum.DotNetNuke);
        //        return true;
        //    }

        //    responseCode = PluginResponseEnum.PasswordUpdateFailed;
        //    description = PluginResponseEnum.GetDescription(responseCode);
        //    return false;
        //}

        //public bool UpdatePassword(
        //    string requestID,
        //    string userName,
        //    string tokenCode,
        //    string passwordNew,
        //    string passwordConfirm,
        //    out string description,
        //    out string responseCode)
        //{
        //    if (IsLockedOut(userName, out description, out responseCode))
        //    {
        //        return false;
        //    }


        //    const int keyLength = CryptographyBase.AesKeySizeEnum.Length192 / 8;
        //    string passwordCurrent = Membership.GetPassword(userName, null) + string.Empty;
        //    string passwordKey = FunctionBase.ConvertToBase64String(
        //        tokenCode
        //            .PadRight(keyLength, ' ')
        //            .Substring(0, keyLength));
        //    passwordNew = CryptographyBase.DecryptSymmetric(passwordKey, passwordNew);
        //    string passwordNewHash = CryptographyBase.Hash(passwordNew, requestID);


        //    if (string.Equals(passwordNewHash, passwordConfirm) &&
        //        Membership.ChangePassword(userName, passwordCurrent, passwordNew))
        //    {
        //        UserBusiness.ClearUserUpdatePassword(userName, LoginProviderEnum.DotNetNuke);
        //        return true;
        //    }

        //    responseCode = PluginResponseEnum.PasswordUpdateFailed;
        //    description = PluginResponseEnum.GetDescription(responseCode);
        //    return false;
        //}

        #endregion
    }
}