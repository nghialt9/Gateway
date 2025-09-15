using System.Collections.Generic;

namespace Plugins.EContractGateway.Enum
{
    /// <summary>
    ///     Document status, response from Savis
    /// </summary>
    public static class DocumentStatusEnum
    {
        public const int Draft = 0;
        public const int Processing = 1;
        public const int Cancel = 2;
        public const int Done = 3;

        public static readonly Dictionary<int, string> StatusDictionary = new Dictionary<int, string>
        {
            { Draft, "Mới tạo" },
            { Processing, "Chưa ký" },
            { Cancel, "Đã hủy" },
            { Done, "Đã ký" }
        };

        public static string GetDescription(this int status)
        {
            return StatusDictionary.TryGetValue(status, out string value) ? value : string.Empty;
        }
    }
}