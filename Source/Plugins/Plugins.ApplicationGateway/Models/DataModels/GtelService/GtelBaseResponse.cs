namespace Plugins.ApplicationGateway.Models.DataModels.GtelService
{
    public class GtelBaseResponse<T>
    {
        public bool Success { get; set; }
        public GtelBaseCode Error { get; set; }
        public T Data { get; set; }
    }

    public class GtelBaseCode
    {
        public string Code { get; set; }
    }
}
