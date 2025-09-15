namespace Plugins.AuthenticationGateway.Controllers
{
    public interface IAuthenticateController
    {
        bool ValidateUser(
            string requestID,
            string userName,
            string password,
            out string responseCode,
            out string description);

        bool ChangePassword(
            string requestID,
            string userName,
            string passwordOld,
            string passwordNew,
            string passwordConfirm,
            out string responseCode,
            out string description);

        bool UpdatePassword(
            string requestID,
            string userName,
            string tokenCode,
            string passwordNew,
            string passwordConfirm,
            out string description,
            out string responseCode);

        bool IsLockedOut(string username, out string responseCode, out string description);
    }
}