namespace ServiceGateway.Log.Models
{
    public sealed class LogData
    {
        public readonly string RequestID;
        public readonly string Message;
        public readonly object Content;
        public readonly string ContentType;
        public readonly bool IsComplete;
        public readonly bool IsHasError;

        public LogData(
            string requestID,
            string message,
            object content,
            string contentType,
            bool isComplete,
            bool isHasError = false)
        {
            RequestID = requestID + string.Empty; // Avoid NULL
            Message = message;
            Content = content;
            ContentType = contentType;
            IsComplete = isComplete;
            IsHasError = isHasError;
        }
    }
}