using Plugins.ApplicationGateway.Models.CAS;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;

namespace Plugins.ApplicationGateway.Business
{
    /// <summary>
    /// Lớp Business chịu trách nhiệm cấu hình và xử lý cho các đối tượng F1RetryJob trong Redis.
    /// </summary>
    public class CacheF1RetryJob<T> : CacheRedisBusiness<T> where T : F1RetryJob
    {
        public CacheF1RetryJob()
        {
            // Cấu hình tương tự như các lớp khác
            IsAutoSync = false;
            IsSupportMultiKeys = false;

            // Quan trọng: Chọn một Database Index chưa được sử dụng để tránh xung đột dữ liệu.
            // Các ví dụ của bạn đã dùng 16 và 18, chúng ta có thể dùng 17.
            DatabaseIndex = 26;

            // Không cần tải lại dữ liệu từ DB lên cache khi khởi động
            IsReloadOnStart = false;
        }

        // Ghi đè phương thức Load nhưng không cần làm gì bên trong,
        // vì các job retry được tạo ra trong quá trình chạy chứ không phải load từ DB.
        protected override void Load(ref SmartDictionary<CacheData> cacheDictionary)
        {
            // Bỏ trống
        }
    }
}