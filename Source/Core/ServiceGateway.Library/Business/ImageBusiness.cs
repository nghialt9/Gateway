using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;

using QRCoder;

using ServiceGateway.Library.Global;

namespace ServiceGateway.Library.Business
{
    public static class ImageBusiness
    {
        public const string ImageBase64Encode = "data:image/png;base64,";

        public static string GenerateQRCode(string data)
        {
            return GenerateQRCode(data, 1);
        }

        public static string GenerateQRCode(string data, int pixelsPerModule)
        {
            return GenerateQRCode(data, pixelsPerModule, null);
        }

        public static string GenerateQRCode(string data, int pixelsPerModule, string sourceIcon, bool isBase64String)
        {
            var image = isBase64String
                ? ConvertBase64StringToImage(sourceIcon)
                : Image.FromFile(sourceIcon);
            Bitmap icon = image == null ? null : new Bitmap(image);
            return GenerateQRCode(data, pixelsPerModule, icon);
        }

        public static string GenerateQRCode(
            string data,
            int pixelsPerModule,
            Bitmap icon,
            Color darkColor = default(Color),
            Color lightColor = default(Color),
            QRCodeGenerator.ECCLevel eccLevel = QRCodeGenerator.ECCLevel.H)
        {
            if (darkColor == default(Color))
            {
                darkColor = Color.Black;
            }

            if (lightColor == default(Color))
            {
                lightColor = Color.White;
            }

            byte[] byteImage;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, eccLevel, true))
            using (QRCode qrCode = new QRCode(qrCodeData))
            using (Bitmap bitmap = qrCode.GetGraphic(pixelsPerModule, darkColor, lightColor, icon))
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Jpeg);
                byteImage = ms.ToArray();
            }

            return Convert.ToBase64String(byteImage);
        }

        public static byte[] ScaleImage(Stream stream, int maxWidth, int maxHeight)
        {
            using (Image image = Image.FromStream(stream))
            using (Bitmap inputImage = new Bitmap(image))
            {
                using (Image scaleImage = ScaleImage(inputImage, maxWidth, maxHeight))
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    scaleImage.Save(memoryStream, image.RawFormat);
                    return memoryStream.ToArray();
                }
            }
        }

        public static Bitmap ScaleImage(Bitmap image, int maxWidth, int maxHeight)
        {
            float ratioWidth = (float) image.Width / maxWidth;
            float ratioHeight = (float) image.Height / maxHeight;
            float ratio = Math.Max(ratioWidth, ratioHeight);

            return ratio <= 1 ? image : ScaleImageByRatio(image, ratio);
        }

        public static Bitmap ScaleImageByRatio(Bitmap image, float ratio)
        {
            int width = (int) (image.Width / ratio);
            int height = (int) (image.Height / ratio);
            Bitmap newImage = new Bitmap(width, height);
            using (Graphics graphic = Graphics.FromImage(newImage))
            {
                graphic.DrawImage(image, 0, 0, width, height);
            }

            return newImage;
        }

        public static Bitmap ScaleImageByHeight(Bitmap image, int maxHeight)
        {
            float ratio = (float) image.Height / maxHeight;
            return ratio <= 1 ? image : ScaleImageByRatio(image, ratio);
        }

        public static Bitmap ScaleImageByWidth(Bitmap image, int maxWidth)
        {
            float ratio = (float) image.Width / maxWidth;
            return ratio <= 1 ? image : ScaleImageByRatio(image, ratio);
        }

        public static Image ConvertBase64StringToImage(string base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
            {
                return null;
            }

            Image image;
            byte[] imageBytes = Convert.FromBase64String(base64String);
            using (MemoryStream memoryStream = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                memoryStream.Write(imageBytes, 0, imageBytes.Length);
                image = Image.FromStream(memoryStream, true);
            }

            return image;
        }

        public static string ConvertImageToBase64(Image image, ImageFormat format)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, format);
                byte[] imageBytes = memoryStream.ToArray();
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }

        public static string GetBase64StringFromStream(Stream stream, int maxWidth, int maxHeight)
        {
            using (Image inputImage = Image.FromStream(stream))
            using (Image image = ScaleImage((Bitmap) inputImage, maxWidth, maxHeight))
            {
                return ConvertImageToBase64(image, inputImage.RawFormat);
            }
        }

        public static string GetBase64StringFromFile(string filePath)
        {
            Image image = GetImageFromFile(filePath);
            return image == null
                ? filePath
                : ConvertImageToBase64(image, image.RawFormat);
        }

        public static Image GetImageFromFile(string filePath)
        {
            return File.Exists(filePath) ? Image.FromFile(filePath) : null;
        }

        public static Image GetImageFromBase64String(string base64String)
        {
            Image image = ConvertBase64StringToImage(base64String);
            RotateByExif(image);

            return image;
        }

        public static Image GetImageFromUrl(string url)
        {
            try
            {
                Image image;
                WebClient client = new WebClient();
                byte[] bytes = client.DownloadData(url);
                using (MemoryStream stream = new MemoryStream(bytes))
                {
                    image = Image.FromStream(stream, true);
                    RotateByExif(image);
                }

                return image;
            }
            catch (Exception exception)
            {
                FunctionBase.Log(exception);
            }

            return new Bitmap(1, 1);
        }

        public static Image GetImageFromBinary(byte[] bytes)
        {
            try
            {
                Image image;
                using (MemoryStream stream = new MemoryStream(bytes))
                {
                    image = Image.FromStream(stream, true);
                    RotateByExif(image);
                }

                return image;
            }
            catch (Exception exception)
            {
                FunctionBase.Log(exception);
            }

            return new Bitmap(1, 1);
        }

        public static void SaveImage(Image image, string filePath, ImageFormat imageFormat)
        {
            string folderPath = Path.GetDirectoryName(filePath);
            FunctionBase.CreateFolder(folderPath);

            Bitmap bitmap = new Bitmap(image);
            bitmap.Save(filePath, imageFormat);
        }

        public static string FormatImageBase64(string imageBase64)
        {
            return $"{ImageBase64Encode}{imageBase64}";
        }

        public static byte[] GetBytes(Image image, ImageFormat format)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, format);
                return memoryStream.ToArray();
            }
        }

        private static void RotateByExif(Image image)
        {
            foreach (PropertyItem prop in image.PropertyItems)
            {
                if (prop.Id == 0x0112) //value of EXIF
                {
                    int orientationValue = image.GetPropertyItem(prop.Id).Value[0];
                    RotateFlipType rotateFlipType = AutoRotate(orientationValue);
                    image.RotateFlip(rotateFlipType);
                    break;
                }
            }
        }

        private static RotateFlipType AutoRotate(int orientationValue)
        {
            RotateFlipType rotateFlipType;
            switch (orientationValue)
            {
                case 1:
                    rotateFlipType = RotateFlipType.RotateNoneFlipNone;
                    break;
                case 2:
                    rotateFlipType = RotateFlipType.RotateNoneFlipX;
                    break;
                case 3:
                    rotateFlipType = RotateFlipType.Rotate180FlipNone;
                    break;
                case 4:
                    rotateFlipType = RotateFlipType.Rotate180FlipX;
                    break;
                case 5:
                    rotateFlipType = RotateFlipType.Rotate90FlipX;
                    break;
                case 6:
                    rotateFlipType = RotateFlipType.Rotate90FlipNone;
                    break;
                case 7:
                    rotateFlipType = RotateFlipType.Rotate270FlipX;
                    break;
                case 8:
                    rotateFlipType = RotateFlipType.Rotate270FlipNone;
                    break;
                default:
                    rotateFlipType = RotateFlipType.RotateNoneFlipNone;
                    break;
            }

            return rotateFlipType;
        }

        public static Image MergeImages(List<Image> images, bool isVertical = true)
        {
            return isVertical ? MergeVertical(images) : MergeHorizontal(images);
        }

        private static Image MergeHorizontal(List<Image> images)
        {
            int nIndex = 0;
            int width = 0;
            int height = 0;

            foreach (Image image in images)
            {
                width += image.Width;
                height = Math.Max(height, image.Height);
            }

            Bitmap finalImage = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(finalImage);
            g.CompositingMode = CompositingMode.SourceOver;

            foreach (Image image in images)
            {
                if (nIndex == 0)
                {
                    g.DrawImage(image, new Point(0, 0));
                    nIndex++;
                    width = image.Width;
                }
                else
                {
                    g.DrawImage(image, new Point(width, 0));
                    width += image.Width;
                }
            }
            g.Dispose();

            return finalImage;
        }

        private static Image MergeVertical(List<Image> images)
        {
            int nIndex = 0;
            int width = 0;
            int height = 0;

            foreach (Image image in images)
            {
                width = Math.Max(width, image.Width);
                height += image.Height;
            }

            Bitmap finalImage = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(finalImage);
            g.CompositingMode = CompositingMode.SourceOver;

            foreach (Image image in images)
            {
                if (nIndex == 0)
                {
                    g.DrawImage(image, new Point(0, 0));
                    nIndex++;
                    height = image.Height;
                }
                else
                {
                    g.DrawImage(image, new Point(0, height));
                    height += image.Height;
                }
            }
            g.Dispose();

            return finalImage;
        }
    }
}