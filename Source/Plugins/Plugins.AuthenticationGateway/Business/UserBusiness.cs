using Plugins.AuthenticationGateway.Controllers;
using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using Plugins.AuthenticationGateway.Providers;
using Plugins.AuthenticationGateway.Tables;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.AuthenticationGateway.Business
{
    public static class UserBusiness
    {
        private static readonly IAuthenticateController ControllerLDAP = new LDAPController();
        private static readonly IAuthenticateController ControllerMembership = new MembershipController();

        private static bool IsLDAPEnable => PluginSetting.Get<bool>(PluginSettingEnum.LDAPEnable);
        private static string SecretKey => PluginSetting.Get(PluginSettingEnum.SecretKey);

        private static IAuthenticateController GetAuthenticateController(string loginProvider)
        {
            return UserBusiness.IsLDAPEnable && loginProvider == LoginProviderEnum.LDAP
                ? UserBusiness.ControllerLDAP
                : UserBusiness.ControllerMembership;
        }

        public static bool ValidateUser(
            string requestID, 
            string username, 
            string password, 
            string loginProvider, 
            out string responseCode,
            out string description)
        {
            IAuthenticateController controller = UserBusiness.GetAuthenticateController(loginProvider);
            string masterKey = FunctionBase.ExtractLeft(UserBusiness.SecretKey + requestID, 32);
            masterKey = FunctionBase.ConvertToBase64String(masterKey);
            string userPassword = CryptographyBase.DecryptSymmetric(masterKey, password);

            return controller.ValidateUser(
                requestID,
                username,
                userPassword,
                out responseCode,
                out description);
        }

        public static bool CreateUser(
            string username, 
            UserDepartmentData department, 
            string loginProvider)
        {
            SQLParameters parameters = new SQLParameters();
            parameters.Add(UserTable.UserName, username);
            parameters.Add(UserTable.BranchCode, department.DepartmentNumber);
            parameters.Add(UserTable.Mobile, department.Mobile);
            parameters.Add(UserTable.StaffID, department.StaffID);

            return loginProvider == LoginProviderEnum.DotNetNuke &&
                   new UserProvider().CreateUser(parameters);
        }

        #region OLD CODE
        //public static bool Login(
        //    string requestID,
        //    string username,
        //    string password,
        //    string loginProvider,
        //    out object user,
        //    out string responseCode,
        //    out string description)
        //{
        //    user = null;

        //    if (UserBusiness.ValidateUser(
        //            requestID,
        //            username,
        //            password,
        //            loginProvider,
        //            out responseCode,
        //            out description) == false)
        //    {
        //        return false;
        //    }

        //    // Get User Info
        //    DataTable dtResult = UserBusiness.GetUser(username, loginProvider);
        //    if (dtResult.Rows.Count == 0)
        //    {
        //        responseCode = PluginResponseEnum.UserLocked;
        //        description = PluginResponseEnum.GetDescription(responseCode);
        //        return false;
        //    }

        //    DataRow row = dtResult.Rows[0];
        //    Dictionary<string, object> dictionary = new Dictionary<string, object>();
        //    dictionary.Add(UserTable.UserID, row[UserTable.UserID].ToString());
        //    dictionary.Add(UserTable.UserName, row[UserTable.UserName].ToString());
        //    dictionary.Add(UserTable.DisplayName, row[UserTable.DisplayName].ToString());
        //    dictionary.Add(UserTable.Email, row[UserTable.Email].ToString());
        //    dictionary.Add(UserTable.IsUpdatePassword, FunctionBase.ToString(row[UserTable.IsUpdatePassword]));
        //    dictionary.Add(UserTable.IsSupperUser, FunctionBase.ToString(row[UserTable.IsSupperUser]));
        //    dictionary.Add(UserTable.DateTimeLastLogin, row[UserTable.DateTimeLastLogin].ToString());
        //    dictionary.Add(UserTable.Gender, row[UserTable.Gender].ToString());
        //    dictionary.Add(UserTable.Mobile, row[UserTable.Mobile].ToString());
        //    dictionary.Add(UserTable.BranchID, row[UserTable.BranchID].ToString());
        //    dictionary.Add(UserTable.BranchCode, row[UserTable.BranchCode].ToString());
        //    dictionary.Add(UserTable.Roles, row[UserTable.Roles].ToString().Split(';'));

        //    user = dictionary;
        //    return true;
        //}

        //private static DataTable GetUser(string userName, string loginProvider)
        //{
        //    return loginProvider == LoginProviderEnum.DotNetNuke
        //        ? new UserProvider().GetUser(userName)
        //        : new DataTable();
        //}

        //public static bool ClearUserUpdatePassword(string userName, string loginProvider)
        //{
        //    return loginProvider == LoginProviderEnum.DotNetNuke &&
        //           new UserProvider().ClearUserUpdatePassword(userName);
        //}

        //public static bool ChangePassword(
        //    string requestID,
        //    string userName,
        //    string passwordOld,
        //    string passwordNew,
        //    string passwordConfirm,
        //    string loginProvider,
        //    out string requestCode,
        //    out string description)
        //{
        //    IAuthenticateController controller = MembershipProvider;
        //    return controller.ChangePassword(
        //        requestID,
        //        userName,
        //        passwordOld,
        //        passwordNew,
        //        passwordConfirm,
        //        out requestCode,
        //        out description);
        //}

        //public static bool ResetPasswordRequest(
        //    string requestID,
        //    string userName,
        //    string loginProvider,
        //    out object userToken)
        //{
        //    userToken = null;

        //    DataTable dtResult = GetUser(userName, loginProvider);
        //    if (dtResult.Rows.Count == 0)
        //    {
        //        return false;
        //    }

        //    string tokenCode = FunctionBase.GetRandomNumber(8);
        //    string expireCode = FunctionBase.GetGUID().Substring(0, 24);

        //    // Add Cache
        //    PasswordResetTokenData tokenData = new PasswordResetTokenData();
        //    tokenData.UserName = userName;
        //    tokenData.DisplayName = dtResult.Rows[0][UserFieldEnum.DisplayName].ToString();
        //    tokenData.TokenCode = tokenCode;
        //    tokenData.ExpireCode = expireCode;
        //    CacheBase.Insert(userName, tokenData);

        //    // Response
        //    userToken = tokenData;
        //    return true;
        //}

        //public static bool ResetPasswordConfirm(
        //    string requestID,
        //    string userName,
        //    string tokenCode,
        //    string passwordNew,
        //    string passwordConfirm,
        //    string loginProvider,
        //    out string responseCode,
        //    out string description)
        //{
        //    PasswordResetTokenData resetTokenData = CacheBase.Receive<PasswordResetTokenData>(userName);
        //    if (resetTokenData == null)
        //    {
        //        responseCode = PluginResponseEnum.ResetTokenInvalid;
        //        description = PluginResponseEnum.GetDescription(responseCode);
        //        return false;
        //    }

        //    string otpHash = CryptographyBase.Hash(resetTokenData.TokenCode, requestID);
        //    if (otpHash != tokenCode)
        //    {
        //        responseCode = PluginResponseEnum.ResetTokenInvalid;
        //        description = PluginResponseEnum.GetDescription(responseCode);
        //        return false;
        //    }

        //    IAuthenticateController controller = MembershipProvider;
        //    bool result = controller.UpdatePassword(
        //        requestID,
        //        userName,
        //        resetTokenData.TokenCode,
        //        passwordNew,
        //        passwordConfirm,
        //        out description,
        //        out responseCode);


        //    if (result)
        //    {
        //        // Remove cache
        //        CacheBase.Remove<PasswordResetTokenData>(userName);
        //    }

        //    return result;
        //}
        #endregion
    }
}