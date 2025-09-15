using System;
using System.Collections.Generic;
using System.IO;

namespace Plugins.ApplicationGateway.Models
{
    public class FileRequestData
    {
        public string KeyName { get; set; }
        public List<FileData> FileDatas { get; set; }
    }

    public class FileResponseData
    {
        public string FileName { get; set; }
        public List<string> Path { get; set; }
        public List<string> PathPublic { get; set; }
    }

    public class FileData
    {
        public string FileName { get; set; }
        public string Extension
        {
            get
            {
                string[] array = FileName.Split('.');
                Array.Reverse(array);

                return array[0];
            }
        }
        public Stream FileContent { get; set; }
    }
}