using System.Drawing;

namespace Plugins.ApplicationGateway.Models
{
    public class ImageData
    {
        public string Link { get; set; }

        public Image Image;

        public int SortOrder { get; set; }
    }
}