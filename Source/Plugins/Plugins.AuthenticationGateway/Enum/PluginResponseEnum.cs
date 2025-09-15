using System.Collections.Generic;

namespace Plugins.AuthenticationGateway.Enum
{
    internal class PluginResponseEnum
    {
        /// <summary>
        /// The Username or Password is incorrect.
        /// </summary>
        public const string UserUnauthorized = "480";

        /// <summary>
        /// User does not have access privileges.
        /// </summary>
        public const string UserLocked = "481";

        /// <summary>
        /// This account has been locked after many time unsuccessful login attempts.
        /// </summary>
        public const string UserTemporaryLocked = "482";

        /// <summary>
        /// Old Password is incorrect or New Password must meet complexity requirements policy.
        /// </summary>
        public const string PasswordUpdateFailed = "483";

        /// <summary>
        /// Reset Token is invalid
        /// </summary>
        public const string ResetTokenInvalid = "484";


        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { UserUnauthorized, UserResourceEnum.InvalidUsernameOrPassword },
            { UserLocked, UserResourceEnum.InvalidPermission },
            { UserTemporaryLocked, UserResourceEnum.AccountIsLocked },
            { PasswordUpdateFailed, UserResourceEnum.InvalidPasswordChanged },
            { ResetTokenInvalid, UserResourceEnum.InvalidPasswordChanged }
    };

        public static string GetDescription(string responseCode)
        {
            return DescriptionDictionary.ContainsKey(responseCode)
                ? DescriptionDictionary[responseCode]
                : string.Empty;
        }
    }
}