using System.Collections.Generic;
using System.IO;

using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace ServiceGateway.Library.Global
{
    public static class CompressionBase
    {
        public static void ExtractFile(
            string filePath,
            string outputFolder,
            out List<string> files,
            string password = null)
        {
            files = new List<string>();

            if (File.Exists(filePath) == false)
            {
                return;
            }

            // Create output folder
            FunctionBase.CreateFolder(outputFolder);

            // Extract files
            using (FileStream input = File.OpenRead(filePath))
            using (ZipFile zipFile = new ZipFile(input))
            {
                if (string.IsNullOrEmpty(password) == false)
                {
                    // AES encrypted entries are handled automatically
                    zipFile.Password = password;
                }

                foreach (ZipEntry zipEntry in zipFile)
                {
                    if (zipEntry.IsFile == false)
                    {
                        // Ignore directories
                        continue;
                    }

                    string fileName = Path.GetFileName(zipEntry.Name);
                    if (string.IsNullOrWhiteSpace(fileName))
                    {
                        continue;
                    }

                    byte[] buffer = new byte[4096];
                    string outputFilePath = Path.Combine(outputFolder, fileName);
                    using (Stream zipStream = zipFile.GetInputStream(zipEntry))
                    using (Stream output = File.Create(outputFilePath))
                    {
                        StreamUtils.Copy(zipStream, output, buffer);
                    }

                    string entryPath = Path.Combine(outputFolder, fileName);
                    files.Add(entryPath);
                }
            }
        }
    }
}