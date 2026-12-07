using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Hosting;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Secure file upload helper with MIME type validation, size limits, and safe file naming.
    /// </summary>
    public static class FileUploadHelper
    {
        // Allowed MIME types by category
        private static readonly Dictionary<string, string[]> AllowedMimeTypes = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "image", new[] { "image/jpeg", "image/png", "image/gif", "image/webp", "image/bmp" } },
            { "document", new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "text/plain", "application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } },
            { "resume", new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" } },
            { "code", new[] { "text/plain", "text/x-csharp", "text/x-c", "text/x-c++", "text/x-java", "text/x-python", "application/json", "text/javascript", "text/x-sql" } }
        };

        // File extension to MIME type mapping for validation
        private static readonly Dictionary<string, string[]> ExtensionMimeMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", new[] { "image/jpeg" } },
            { ".jpeg", new[] { "image/jpeg" } },
            { ".png", new[] { "image/png" } },
            { ".gif", new[] { "image/gif" } },
            { ".webp", new[] { "image/webp" } },
            { ".bmp", new[] { "image/bmp" } },
            { ".pdf", new[] { "application/pdf" } },
            { ".doc", new[] { "application/msword" } },
            { ".docx", new[] { "application/vnd.openxmlformats-officedocument.wordprocessingml.document" } },
            { ".txt", new[] { "text/plain" } },
            { ".xls", new[] { "application/vnd.ms-excel" } },
            { ".xlsx", new[] { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } },
            { ".cs", new[] { "text/plain", "text/x-csharp" } },
            { ".cpp", new[] { "text/plain", "text/x-c++" } },
            { ".c", new[] { "text/plain", "text/x-c" } },
            { ".java", new[] { "text/plain", "text/x-java" } },
            { ".py", new[] { "text/plain", "text/x-python" } },
            { ".js", new[] { "text/plain", "text/javascript" } },
            { ".json", new[] { "application/json", "text/plain" } },
            { ".sql", new[] { "text/plain", "text/x-sql" } }
        };

        // Maximum file sizes by category (in bytes)
        public static readonly Dictionary<string, long> MaxFileSizes = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase)
        {
            { "image", 2 * 1024 * 1024 },      // 2 MB
            { "document", 10 * 1024 * 1024 },  // 10 MB
            { "resume", 5 * 1024 * 1024 },     // 5 MB
            { "code", 1 * 1024 * 1024 },       // 1 MB
            { "csv", 2 * 1024 * 1024 }         // 2 MB
        };

        /// <summary>
        /// Validates a file upload against allowed types and size limits.
        /// </summary>
        /// <param name="file">The HttpPostedFile to validate.</param>
        /// <param name="category">The category (image, document, resume, code, csv).</param>
        /// <param name="errorMessage">Output error message if validation fails.</param>
        /// <returns>True if valid, false otherwise.</returns>
        public static bool ValidateFile(HttpPostedFile file, string category, out string errorMessage)
        {
            errorMessage = null;

            if (file == null || file.ContentLength == 0)
            {
                errorMessage = "No file was uploaded.";
                return false;
            }

            // Check file size
            long maxSize;
            if (!MaxFileSizes.TryGetValue(category, out maxSize))
            {
                maxSize = 5 * 1024 * 1024; // Default 5 MB
            }

            if (file.ContentLength > maxSize)
            {
                errorMessage = $"File size exceeds maximum allowed ({FormatBytes(maxSize)}).";
                return false;
            }

            // Check file extension
            string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(extension))
            {
                errorMessage = "File has no extension.";
                return false;
            }

            // Validate MIME type matches extension
            string detectedMime = DetectMimeType(file);
            if (string.IsNullOrEmpty(detectedMime))
            {
                errorMessage = "Could not determine file type.";
                return false;
            }

            // Get allowed MIME types for extension
            string[] allowedMimesForExt;
            if (!ExtensionMimeMap.TryGetValue(extension, out allowedMimesForExt))
            {
                errorMessage = $"File type '{extension}' is not allowed.";
                return false;
            }

            // Check if detected MIME matches allowed MIME types for this extension
            bool mimeMatches = false;
            foreach (var allowedMime in allowedMimesForExt)
            {
                if (string.Equals(detectedMime, allowedMime, StringComparison.OrdinalIgnoreCase))
                {
                    mimeMatches = true;
                    break;
                }
            }

            if (!mimeMatches)
            {
                errorMessage = $"File content does not match its extension. Expected: {string.Join(", ", allowedMimesForExt)}, Got: {detectedMime}";
                return false;
            }

            // Check if MIME type is allowed for the category
            string[] allowedCategoryMimes;
            if (!AllowedMimeTypes.TryGetValue(category, out allowedCategoryMimes))
            {
                errorMessage = $"Invalid category: {category}";
                return false;
            }

            bool categoryAllowed = false;
            foreach (var catMime in allowedCategoryMimes)
            {
                if (string.Equals(detectedMime, catMime, StringComparison.OrdinalIgnoreCase))
                {
                    categoryAllowed = true;
                    break;
                }
            }

            if (!categoryAllowed)
            {
                errorMessage = $"File type not allowed for {category} uploads.";
                return false;
            }

            if (string.Equals(category, "image", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    file.InputStream.Position = 0;
                    using (var image = Image.FromStream(file.InputStream, false, true))
                    {
                        if (image.Width <= 0 || image.Height <= 0 || image.Width > 6000 || image.Height > 6000)
                            throw new InvalidDataException();
                    }
                    file.InputStream.Position = 0;
                }
                catch
                {
                    file.InputStream.Position = 0;
                    errorMessage = "The uploaded file is not a valid supported image.";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Detects MIME type by reading file header (magic bytes).
        /// </summary>
        private static string DetectMimeType(HttpPostedFile file)
        {
            try
            {
                // Read first 16 bytes for magic number detection
                byte[] header = new byte[16];
                file.InputStream.Position = 0;
                int bytesRead = file.InputStream.Read(header, 0, header.Length);
                file.InputStream.Position = 0;

                if (bytesRead < 4) return null;

                // PDF: %PDF
                if (header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46)
                    return "application/pdf";

                // JPEG: FF D8 FF
                if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                    return "image/jpeg";

                // PNG: 89 50 4E 47 0D 0A 1A 0A
                if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                    header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
                    return "image/png";

                // GIF: GIF87a or GIF89a
                if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38 &&
                    (header[4] == 0x37 || header[4] == 0x39) && header[5] == 0x61)
                    return "image/gif";

                // WebP: RIFF....WEBP
                if (header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                    header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
                    return "image/webp";

                // BMP: BM
                if (header[0] == 0x42 && header[1] == 0x4D)
                    return "image/bmp";

                // ZIP-based (DOCX, XLSX): PK\x03\x04
                if (header[0] == 0x50 && header[1] == 0x4B && header[2] == 0x03 && header[3] == 0x04)
                {
                    // Need to check internal structure to differentiate DOCX vs XLSX
                    // For now, return generic ZIP - will be validated by extension
                    return "application/zip";
                }

                // OLE Compound Document (DOC, XLS): D0 CF 11 E0
                if (header[0] == 0xD0 && header[1] == 0xCF && header[2] == 0x11 && header[3] == 0xE0)
                {
                    return "application/msword"; // Could be DOC or XLS
                }

                // Text files - check for UTF-8 BOM or ASCII
                if (IsTextFile(header, bytesRead))
                {
                    return "text/plain";
                }

                return "application/octet-stream";
            }
            catch
            {
                return null;
            }
        }

        private static bool IsTextFile(byte[] header, int length)
        {
            // Check for UTF-8 BOM
            if (length >= 3 && header[0] == 0xEF && header[1] == 0xBB && header[2] == 0xBF)
                return true;

            // Check for UTF-16 BOM
            if (length >= 2 && ((header[0] == 0xFF && header[1] == 0xFE) || (header[0] == 0xFE && header[1] == 0xFF)))
                return true;

            // Check if all bytes are printable ASCII or common whitespace
            for (int i = 0; i < length; i++)
            {
                byte b = header[i];
                if (b < 0x20 && b != 0x09 && b != 0x0A && b != 0x0D) // Not tab, LF, CR
                    return false;
                if (b > 0x7E) // Not printable ASCII
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Generates a safe, unique filename.
        /// </summary>
        public static string GenerateSafeFileName(string originalFileName, string prefix = "")
        {
            string extension = Path.GetExtension(originalFileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(extension))
                extension = ".bin";

            string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            string random = Guid.NewGuid().ToString("N").Substring(0, 8);
            string safePrefix = string.IsNullOrEmpty(prefix) ? "" : prefix + "_";

            return $"{safePrefix}{timestamp}_{random}{extension}";
        }

        /// <summary>
        /// Saves an uploaded file securely.
        /// </summary>
        /// <param name="file">The HttpPostedFile to save.</param>
        /// <param name="category">The category for validation.</param>
        /// <param name="subDirectory">Subdirectory under ~/Uploads/ (e.g., "resumes", "avatars").</param>
        /// <param name="savedPath">Output: the relative path where file was saved.</param>
        /// <param name="errorMessage">Output error message if save fails.</param>
        /// <returns>True if saved successfully, false otherwise.</returns>
        public static bool SaveFile(HttpPostedFile file, string category, string subDirectory, out string savedPath, out string errorMessage)
        {
            savedPath = null;
            errorMessage = null;

            if (!ValidateFile(file, category, out errorMessage))
                return false;

            try
            {
                string fileName = GenerateSafeFileName(file.FileName, category);
                
                string uploadRoot = HostingEnvironment.MapPath("~/Uploads/");
                if (string.IsNullOrEmpty(uploadRoot))
                {
                    errorMessage = "Upload directory not configured.";
                    return false;
                }

                string targetDir = Path.Combine(uploadRoot, subDirectory);
                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                string fullPath = Path.Combine(targetDir, fileName);
                file.SaveAs(fullPath);

                savedPath = $"~/Uploads/{subDirectory}/{fileName}";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Error saving file: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Formats bytes as human-readable string.
        /// </summary>
        private static string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB" };
            int i = 0;
            double size = bytes;
            while (size >= 1024 && i < suffixes.Length - 1)
            {
                size /= 1024;
                i++;
            }
            return $"{size:0.##} {suffixes[i]}";
        }

        /// <summary>
        /// Deletes a file safely.
        /// </summary>
        public static bool DeleteFile(string relativePath)
        {
            try
            {
                if (string.IsNullOrEmpty(relativePath)) return false;
                
                string fullPath = HostingEnvironment.MapPath(relativePath);
                if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Result of a file upload operation.
    /// </summary>
    public class FileUploadResult
    {
        public bool Success { get; set; }
        public string RelativePath { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; }
        public string ErrorMessage { get; set; }
    }
}
