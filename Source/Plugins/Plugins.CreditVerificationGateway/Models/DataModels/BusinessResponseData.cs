using ServiceGateway.Model.Enum;

namespace Plugins.CreditVerificationGateway.Models.DataModels
{
    public class BusinessResponseData
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public static BusinessResponseData Succeed(object data)
        {
            return new BusinessResponseData
            {
                Code = ResponseEnum.Success,
                Message = "succeed",
                Data = data
            };
        }

        public static BusinessResponseData ClientError(string message)
        {
            return new BusinessResponseData
            {
                Code = ResponseEnum.BadRequest,
                Message = message,
            };
        }

        public static BusinessResponseData Error = new BusinessResponseData
        {
            Code = ResponseEnum.Error,
            Message = "error",
        };

        public static BusinessResponseData NoContent = new BusinessResponseData
        {
            Code = "204",
            Message = "NoContent",
        };

        public static BusinessResponseData UnAuthorized = new BusinessResponseData
        {
            Code = "501",
            Message = "UnAuthorized",
        };
    }
}
