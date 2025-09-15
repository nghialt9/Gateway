namespace ServiceGateway.Core.Enum
{
    public static class ChannelEnum
    {
        public const string WebApp = "1";
        public const string WebService = "2";
        public const string MobileApp = "3";


        public static AppTypeEnum GetAppType(string channelID)
        {
            switch (channelID)
            {
                case WebApp:
                    return AppTypeEnum.Web;

                case MobileApp:
                    return AppTypeEnum.Mobile;

                default:
                    return AppTypeEnum.Service;
            }
        }
    }
}