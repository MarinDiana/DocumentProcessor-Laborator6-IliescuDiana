namespace DocumentProcessor.Core.Models
{
    public class ProcessingResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string SavedPath { get; set; }

        public ProcessingResult(bool isSuccess, string message, string savedPath)
        {
            IsSuccess = isSuccess;
            Message = message;
            SavedPath = savedPath;
        }
    }
}