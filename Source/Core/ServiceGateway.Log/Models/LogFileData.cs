namespace ServiceGateway.Log.Models
{
    public class LogFileData
    {
        public string FolderPath { get; }
        public string FilePath { get; }
        public string FileContent { get; }

        public LogFileData(string folderPath, string filePath, string fileContent)
        {
            FolderPath = folderPath;
            FilePath = filePath;
            FileContent = fileContent;
        }
    }
}