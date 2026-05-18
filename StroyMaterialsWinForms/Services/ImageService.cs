using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using StroyMaterialsWinForms.Data;

namespace StroyMaterialsWinForms.Services
{
    public static class ImageService
    {
        public static string DefaultImageRelativePath
        {
            get { return "Images\\picture.png"; }
        }

        public static string ResolveImagePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                relativePath = DefaultImageRelativePath;
            }

            string path = Path.IsPathRooted(relativePath) ? relativePath : Path.Combine(Db.AppDirectory, relativePath);
            if (!File.Exists(path))
            {
                path = Path.Combine(Db.AppDirectory, DefaultImageRelativePath);
            }

            return path;
        }

        public static Image LoadImageCopy(string relativePath)
        {
            string path = ResolveImagePath(relativePath);
            using (Image original = Image.FromFile(path))
            {
                return new Bitmap(original);
            }
        }

        public static string SaveProductImage(string sourceFile, string article)
        {
            Directory.CreateDirectory(Db.ImagesDirectory);
            string safeArticle = MakeSafeFileName(article);
            string fileName = safeArticle + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
            string destination = Path.Combine(Db.ImagesDirectory, fileName);

            using (Image source = Image.FromFile(sourceFile))
            using (Bitmap target = new Bitmap(300, 200))
            using (Graphics graphics = Graphics.FromImage(target))
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                Rectangle rectangle = GetScaledRectangle(source.Width, source.Height, 300, 200);
                graphics.DrawImage(source, rectangle);
                target.Save(destination, ImageFormat.Jpeg);
            }

            return "Images\\" + fileName;
        }

        public static void DeleteIfCustomImage(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || relativePath.Equals(DefaultImageRelativePath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string path = ResolveImagePath(relativePath);
            string defaultPath = ResolveImagePath(DefaultImageRelativePath);
            if (string.Equals(path, defaultPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Если файл занят системой, удаление будет пропущено без аварийного завершения приложения.
            }
        }

        private static Rectangle GetScaledRectangle(int sourceWidth, int sourceHeight, int targetWidth, int targetHeight)
        {
            double scale = Math.Min((double)targetWidth / sourceWidth, (double)targetHeight / sourceHeight);
            int width = (int)Math.Round(sourceWidth * scale);
            int height = (int)Math.Round(sourceHeight * scale);
            int x = (targetWidth - width) / 2;
            int y = (targetHeight - height) / 2;
            return new Rectangle(x, y, width, height);
        }

        private static string MakeSafeFileName(string value)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return string.IsNullOrWhiteSpace(value) ? "product" : value;
        }
    }
}
