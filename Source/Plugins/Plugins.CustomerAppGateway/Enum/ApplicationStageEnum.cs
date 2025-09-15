using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Enum
{
    public static class ApplicationStageEnum
    {
        public const string Pending = "Pending";
        public const string Inprogress = "Inprogress";
        public const string SendBack = "Sendback";

        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Cancel = "Cancel";
        public const string Deleted = "Deleted";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { Pending, "Đã gửi" },
            { Inprogress, "Đang xử lý" },
            { SendBack, "Chờ bổ sung" },
            { Approved, "Hoàn tất" },
            { Rejected, "Bị từ chối" },
            { Cancel, "Bị hủy" },
            { Deleted, "Đã xóa" }
    };

        public static string GetDescription(string stage)
        {
            if (string.IsNullOrWhiteSpace(stage))
            {
                return string.Empty;
            }

            return Descriptions.ContainsKey(stage) ? Descriptions[stage] : Descriptions[Inprogress];
        }
    }
}