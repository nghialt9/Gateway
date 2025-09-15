using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;

namespace ServiceGateway.Core.Business
{
    public static class TokenBusiness
    {
        public static string GenerateToken(SessionData session)
        {
            // New Token
            TokenData token = new TokenData();
            token.TokenCode = FunctionBase.GetGUID();
            token.AppType = session.AppType;
            token.OwnerID = session.OwnerID;
            token.UserName = session.UserName;
            token.DateTimeCreate = FunctionBase.FormatDate(FunctionBase.GetCurrentDateTime());

            // Try get current Session
            TokenSessionData tokenSession = CacheBase.Receive<TokenSessionData>(token.OwnerID);
            if (tokenSession == null)
            {
                tokenSession = new TokenSessionData();
                tokenSession.OwnerID = token.OwnerID;
                tokenSession.UserProfile = session.UserProfile;
            }
            else
            {
                // Update lasted profile
                tokenSession.UserProfile = session.UserProfile;

                // Try remove previous token
                if (tokenSession.Tokens.TryRemove(session.AppType, out string previousToken))
                {
                    CacheBase.Remove<TokenData>(previousToken);
                }
            }

            tokenSession.Tokens.TryAdd(session.AppType, token.TokenCode);

            // Update Cache
            CacheBase.Insert(token.TokenCode, token);
            CacheBase.Update(tokenSession.OwnerID, tokenSession);

            return token.TokenCode;
        }

        public static bool TryGetToken(string accessToken, out object userProfile)
        {
            userProfile = null;
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return false;
            }

            TokenData token = CacheBase.Receive<TokenData>(accessToken);
            if (token == null)
            {
                return false;
            }

            TokenSessionData tokenSession = CacheBase.Receive<TokenSessionData>(token.OwnerID);
            if (tokenSession == null ||
                tokenSession.Tokens.Values.Contains(accessToken) == false)
            {
                return false;
            }

            userProfile = tokenSession.UserProfile;
            return true;
        }
    }
}