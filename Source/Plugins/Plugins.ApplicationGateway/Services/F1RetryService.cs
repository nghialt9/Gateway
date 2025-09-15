using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.CAS;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Plugins.ApplicationGateway.Services
{
    public class F1RetryWorker
    {
        // --- Cấu hình cho Worker ---

        /// <summary>
        /// Số lần thử lại tối đa trước khi từ bỏ một job.
        /// </summary>
        private const int MaxRetries = 5;

        /// <summary>
        /// Khoảng thời gian (giây) giữa mỗi lần quét tìm job mới.
        /// </summary>
        private const int PollingIntervalSeconds = 30;

        /// <summary>
        /// Thời gian chờ (giây) cho lần thử lại đầu tiên.
        /// </summary>
        private const int InitialDelaySeconds = 60;

        /// <summary>
        /// Bắt đầu tiến trình worker. Vòng lặp này sẽ chạy vô tận.
        /// </summary>
        public void Start()
        {
            while (true)
            {
                try
                {
                    // Lấy tất cả các job từ cache.
                    // CẢNH BÁO: Thao tác này không hiệu quả nếu có số lượng job rất lớn.
                    var allJobs = CacheBase.Receive<F1RetryJob>();

                    // Lọc trong bộ nhớ để tìm các job đã đến hạn xử lý.
                    var dueJobs = allJobs.Where(job => job != null && !string.IsNullOrEmpty(job.JobKey) && job.ExecuteAt <= DateTime.Now).ToList();

                    if (dueJobs.Any())
                    {
                        LogController.LogInfo($"Found {dueJobs.Count} job(s) due for processing.");

                        foreach (var job in dueJobs)
                        {
                            ProcessSingleJob(job);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Ghi log nếu có lỗi nghiêm trọng xảy ra trong vòng lặp chính của worker.
                    LogController.LogError("An unexpected error occurred in the F1RetryWorker main loop  {ex}");
                }

                // Đợi một khoảng thời gian trước khi bắt đầu chu kỳ quét mới.
                Thread.Sleep(PollingIntervalSeconds * 1000);
            }
        }

        /// <summary>
        /// Xử lý logic cho một job cụ thể.
        /// </summary>
        private void ProcessSingleJob(F1RetryJob job)
        {
            try
            {
                if (string.IsNullOrEmpty(job.JobKey))
                {
                    LogController.LogError(" empty JobKey. The job will be skip.");
                    return;
                }
                LogController.LogInfo($"Processing job: {job.JobKey}, Current retries: {job.TimesRetry}");

                // Gọi lại logic nghiệp vụ gốc.
                bool success = ExecuteOriginalLogic(job.RequestData, out string errorMessage);

                if (success)
                {
                    LogController.LogInfo($"Job {job.JobKey} completed successfully.");
                    // Xóa job khỏi cache vì đã xử lý thành công.
                    CacheBase.Remove<F1RetryJob>(job.JobKey);
                }
                else
                {
                    // Thử lại thất bại, chuẩn bị cho lần tiếp theo.
                    HandleFailedAttempt(job, errorMessage);
                }
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu có sự cố khi xử lý một job cụ thể.
                LogController.LogError($"An error occurred while processing job {job.JobKey} - {ex}");
                // Vẫn xử lý như một lần thất bại.
                HandleFailedAttempt(job, ex.Message);
            }
        }

        /// <summary>
        /// Xử lý khi một lần thử lại bị thất bại.
        /// </summary>
        private void HandleFailedAttempt(F1RetryJob job, string errorMessage)
        {
            LogController.LogError($"Attempt for job {job.JobKey} failed: {errorMessage}");

            job.TimesRetry++;
            job.LastErrorMessage = errorMessage;

            if (job.TimesRetry >= MaxRetries)
            {
                // Đã đạt số lần thử lại tối đa, từ bỏ job này.
                LogController.LogError($"Job {job.JobKey} has failed after {MaxRetries} retries and will be removed. Last error: {errorMessage}");
                // Xóa job khỏi hàng đợi retry.
                CacheBase.Remove<F1RetryJob>(job.JobKey);
            }
            else
            {
                // Lên lịch lại cho job với thời gian chờ tăng gấp đôi (Exponential Backoff).
                int nextDelaySeconds = InitialDelaySeconds * (int)Math.Pow(2, job.TimesRetry);
                job.ExecuteAt = DateTime.Now.AddSeconds(nextDelaySeconds);

                LogController.LogInfo($"Re-scheduling job {job.JobKey} to run at {job.ExecuteAt}. Next attempt: {job.TimesRetry + 1}.");

                // Cập nhật lại job trong cache với thông tin mới.
                CacheBase.Update<F1RetryJob>(job.JobKey, job);
            }
        }

        /// <summary>
        /// Nơi chứa logic nghiệp vụ gốc để gọi các service F1.
        /// BẠN CẦN THAY THẾ PHẦN GIẢ LẬP BẰNG CODE GỌI SERVICE THỰC TẾ.
        /// </summary>
        private bool ExecuteOriginalLogic(ApplicationUpdateRequestData request, out string message)
        {
            // === THAY THẾ CODE DƯỚI ĐÂY BẰNG LOGIC GỌI SERVICE THỰC TẾ CỦA BẠN ===

            bool result;
            if (FunctionBase.IsInArray(request.F1UpdateType, F1UpdateTypeEnum.Approve))
            {
                // Ví dụ gọi service thật
                // result = new F1RestService(request.RequestID).UpdateApplication(..., out message);
            }
            else
            {
                // Ví dụ gọi service thật
                // result = new F1RestService(request.RequestID).CancelRejectApplication(..., out message);
            }

            // Để phục vụ demo, ta giả lập kết quả trả về.
            // Trong thực tế, bạn sẽ nhận kết quả từ các lệnh gọi service ở trên.
            message = "Simulated execution result.";
            result = new Random().Next(0, 3) == 0; // Giả lập 1/3 khả năng thành công

            return result;
        }
    }
}