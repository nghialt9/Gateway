using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Models.DataModels
{
    public class BusinessResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public static BusinessResponse Succeed(object data)
        {
            return new BusinessResponse
            {
                Code = ResponseEnum.Success,
                Message = "succeed",
                Data = data
            };
        }

        public static BusinessResponse ClientError(string message)
        {
            return new BusinessResponse
            {
                Code = ResponseEnum.BadRequest,
                Message = message,
            };
        }

        public static BusinessResponse Error = new BusinessResponse
        {
            Code = ResponseEnum.Error,
            Message = "error",
        };
    }
}
