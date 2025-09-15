namespace Plugins.AuthenticationGateway.Enum
{
    public static class UserResourceEnum
    {
        public const string InvalidPasswordChanged =
            "Old Password is incorrect or New Password must meet complexity requirements policy.";

        public const string InvalidPermission = "User does not have access privileges.";

        public const string InvalidUsernameOrPassword = "The Username or Password is incorrect.";

        public const string AccountIsLocked =
            "This account has been locked after many time unsuccessful login attempts.";
    }
}