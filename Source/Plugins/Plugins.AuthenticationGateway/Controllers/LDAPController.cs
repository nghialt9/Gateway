using System;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;

using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.AuthenticationGateway.Controllers
{
    public class LDAPController : IAuthenticateController
    {
        private static string LDAPUrl => PluginSetting.Get(PluginSettingEnum.LDAPUrl);
        private static string LDAPUsername => PluginSetting.Get(PluginSettingEnum.LDAPUsername);
        private static string LDAPPassword => PluginSetting.Get(PluginSettingEnum.LDAPPassword);

        public bool ValidateUser(
            string requestID, 
            string username, 
            string password, 
            out string responseCode, 
            out string description)
        {
            responseCode = PluginResponseEnum.UserUnauthorized;
            description = PluginResponseEnum.GetDescription(responseCode);

            try
            {
                bool result = LDAPController.ValidateCredentials(LDAPController.LDAPUrl, username, password);
                if (result == false)
                {
                    return false;
                }

                if (IsLockedOut(username, out responseCode, out description))
                {
                    return false;
                }

                // User Synchronize & Password Synchronize
                UserDepartmentData department = GetDepartment(LDAPUrl, username);
                MembershipController controller = new MembershipController();
                return controller.GetUserNameByEmail(username) == null
                    ? controller.CreateUser(username, password, department)
                    : controller.UpdatePassword(username, password);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool IsLockedOut(string username, out string responseCode, out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;

            UserPrincipal user = LDAPController.GetUser(LDAPController.LDAPUrl, username);
            if (user == null)
            {
                responseCode = PluginResponseEnum.UserUnauthorized;
                description = PluginResponseEnum.GetDescription(responseCode);
                return true;
            }

            if (user.IsAccountLockedOut())
            {
                responseCode = PluginResponseEnum.UserLocked;
                description = PluginResponseEnum.GetDescription(responseCode);
                return true;
            }

            return false;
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

        private static bool ValidateCredentials(string domain, string username, string password)
        {
            using (PrincipalContext context = new PrincipalContext(ContextType.Domain, domain))
            {
                return context.ValidateCredentials(username, password);
            }
        }

        private static UserPrincipal GetUser(string domain, string findUsername)
        {
            using (PrincipalContext context = new PrincipalContext(
                ContextType.Domain, domain, null, 
                ContextOptions.Negotiate, LDAPController.LDAPUsername, LDAPController.LDAPPassword))
            {
                return UserPrincipal.FindByIdentity(context, IdentityType.UserPrincipalName, findUsername);
            }
        }

        public static UserDepartmentData GetDepartment(string domain, string findUsername)
        {
            UserDepartmentData department = new UserDepartmentData();
            department.DepartmentNumber = "0000";

            using (PrincipalContext context = new PrincipalContext(
                ContextType.Domain, domain, null,
                ContextOptions.Negotiate, LDAPController.LDAPUsername, LDAPController.LDAPPassword))
            {
                UserPrincipal user = UserPrincipal.FindByIdentity(context, IdentityType.UserPrincipalName, findUsername);
                if (user != null)
                {
                    department.Mobile = user.VoiceTelephoneNumber;
                    department.StaffID = user.EmployeeId;

                    if (user.GetUnderlyingObject() is DirectoryEntry dirEntry && 
                        dirEntry.Properties.Contains("DepartmentNumber"))
                    {
                        department.DepartmentNumber = dirEntry.Properties["DepartmentNumber"].Value.ToString();
                    }
                }
            }

            return department;
        }
    }
}