using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;
// NOTE: These System.Drawing imports are NOT recommended for modern ASP.NET Core on Linux/Docker.
// They are kept here to compile with your original code, but consider migrating to SixLabors.ImageSharp.
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace CMG_Retail_ERP_Service.Helpers
{
    /// <summary>
    /// A static helper class to handle common file operations.
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Saves a file to a specified subfolder within the application's content root.
        /// Compresses image files larger than 2MB.
        /// </summary>
        /// <returns>A tuple containing the full physical path and the relative web path for the saved file.</returns>
        public static async Task<(string physicalPath, string relativeWebPath, string fileType)> SaveFileAsync(IWebHostEnvironment webHostEnvironment, IFormFile file, string subfolder, string fileName)
        {
            // 1. Get the absolute directory path
            // e.g., C:\AppRoot\Uploads/User/Success
            var uploadPath = Path.Combine(webHostEnvironment.ContentRootPath, subfolder);

            // 2. Create the directory if it doesn't exist
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // 3. Create a unique, timestamp-based file name
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var fileExtension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{fileName}_{timestamp}{fileExtension}";

            // 4. Combine the path and filename to get the FULL PHYSICAL PATH
            var physicalPath = Path.Combine(uploadPath, uniqueFileName);

            // 5. Check if the file is an image and larger than 2MB
            if (file.ContentType.StartsWith("image/") && file.Length > 2 * 1024 * 1024)
            {
                // ** WARNING: System.Drawing is NOT cross-platform. Use SixLabors.ImageSharp instead. **
                using var image = Image.FromStream(file.OpenReadStream());
                var jpegEncoder = GetEncoder(ImageFormat.Jpeg);

                if (jpegEncoder != null)
                {
                    var encoderParams = new EncoderParameters(1);
                    // Set compression quality to 50%
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 50L);

                    image.Save(physicalPath, jpegEncoder, encoderParams);
                }
                else
                {
                    // fallback to just saving the image if encoder is not found
                    await using var stream = new FileStream(physicalPath, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
            }
            else
            {
                // Save file directly (for non-images or small images)
                await using var stream = new FileStream(physicalPath, FileMode.Create);
                await file.CopyToAsync(stream);
            }

            // 6. --- Calculate the Relative Web Path for Database Storage ---
            // This path is relative to ContentRootPath (e.g., "Uploads/User/Success/FileName.xlsx").
            // It uses forward slashes '/' which are standard for web URLs.
            var relativeWebPath = Path.Combine(subfolder, uniqueFileName).Replace('\\', '/');
            
            var fileType = file.ContentType.Split('/')[1].ToLower();


            // Return the full physical path (for server use) and the relative web path (for database/URL use)
            return (physicalPath, relativeWebPath, fileType);
        }

        /// <summary>
        /// Helper to get the ImageCodecInfo needed for specific formats (like JPEG) for compression.
        /// </summary>
        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            // This uses LINQ to find the appropriate encoder from the system's list.
            return ImageCodecInfo.GetImageDecoders().FirstOrDefault(c => c.FormatID == format.Guid);
        }
    }
}