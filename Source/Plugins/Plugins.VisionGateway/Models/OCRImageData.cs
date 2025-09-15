using Plugins.VisionGateway.Enum;

namespace Plugins.VisionGateway.Models
{
    public class OCRImageData
    {
        public OCRImageData(string imageUrl, bool isIdentityFront)
        {
            Link = imageUrl;
            IsIdentityFront = isIdentityFront;
            ImageName = isIdentityFront ? ImageEnum.IdentityFront : ImageEnum.IdentityBack;
        }

        public string ImageName { get; set; }
        public string Link { get; set; }
        public byte[] ImageContent { get; set; }
        public bool IsIdentityFront { get; set; }
    }
}
