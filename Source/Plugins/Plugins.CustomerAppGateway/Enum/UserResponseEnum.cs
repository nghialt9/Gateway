using System.Collections.Generic;
using System.Threading;

using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class UserResponseEnum
    {
        public const string UserExisted = ResponseEnum.Conflict;
        public const string UserNotExist = ResponseEnum.NotFound;
        public const string UserLocked = ResponseEnum.Locked;
        public const string UserUnauthorized = ResponseEnum.Unauthorized;

        public const string CardNotActivated = ResponseEnum.NotAvailable;

        public const string PasswordInvalid = ResponseEnum.BadRequest;

        public const string UserHasCard = "431";

        public const string ECOMOnOffLock = "464";

        public const string UserOrIdentityNotExist = ResponseEnum.MethodNotAllowed;

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
        {
            {
                UserExisted, new ResourceLanguageData()
                    .Add(CultureEnum.English, "User Is Existed")
                    .Add(CultureEnum.Vietnamese, "Tài khoản đã được đăng ký trước đây")
            },
            {
                UserNotExist, new ResourceLanguageData()
                    .Add(CultureEnum.English, "User Not Found")
                    .Add(CultureEnum.Vietnamese, "Tài khoản không tồn tại")
            },
            {
                UserLocked, new ResourceLanguageData()
                    .Add(CultureEnum.English, "User Is Locked")
                    .Add(CultureEnum.Vietnamese, "Tài khoản đã bị khóa")
            },
            {
                UserUnauthorized, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Wrong Username or Password")
                    .Add(CultureEnum.Vietnamese, "Sai Tên đăng nhập hoặc Mật khẩu")
            },


            {
                CardNotActivated, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Card Not Activated")
                    .Add(CultureEnum.Vietnamese, "Thẻ chưa được kích hoạt")
            },

            {
                PasswordInvalid, new ResourceLanguageData()
                    .Add(CultureEnum.English, "Password invalid, it must have minimum 8 characters, upper character, lower character, number and special character.")
                    .Add(CultureEnum.Vietnamese, "Mật khẩu không hợp lệ. Mật khẩu phải có tối thiểu 8 kí tự, có ký tự chữ hoa, chữ thường, số và ký tự đặc biệt.")
            },


            {
                UserHasCard, new ResourceLanguageData()
                    .Add(CultureEnum.English, "You already has card, please provide the last 4 number of card.")
                    .Add(CultureEnum.Vietnamese, "Bạn đã có thẻ trên hệ thống, vui lòng cung cấp thông tin 4 số cuối thẻ.")
            },
            {
                ECOMOnOffLock, new ResourceLanguageData()
                    .Add(CultureEnum.English, "You have exceeded the number of eCommerce ON/OFF times per day. Please contact hotline 19006515 for support.")
                    .Add(CultureEnum.Vietnamese, "Quý khách đã vượt quá số lần ON/OFF thanh toán trực tuyến trong ngày. Vui lòng liên hệ hotline 19006515 để được hỗ trợ.")
            },
            {
                UserOrIdentityNotExist, new ResourceLanguageData()
                    .Add(CultureEnum.English, "User or identity not correct. Please check and submit again.")
                    .Add(CultureEnum.Vietnamese, "Tài khoản hoặc giấy tờ tùy thân không hợp lệ. Vui lòng kiểm tra lại.")
            }
        };


        public static string GetDescription(string responseCode)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            string cultureCode = Thread.CurrentThread.CurrentCulture.Name;
            return resource.Get(cultureCode);
        }
    }
}