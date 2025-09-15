namespace Plugins.VisionGateway.Models
{
    public class FaceImageData
    {
        public string FileName { get; set; }
        public string MediaType { get; set; }
        public string Link { get; }
        public string ParameterKey { get; }
        public byte[] Content { get; set; }

        public FaceImageData(string link, string parameterKey, string fileName)
        {
            Link = link;
            ParameterKey = parameterKey;
            FileName = fileName;
        }
    }
}