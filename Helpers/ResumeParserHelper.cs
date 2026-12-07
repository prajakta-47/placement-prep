using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Native .NET Framework 4.7.2 text extraction helper for .docx, .txt, and fallback .pdf files.
    /// </summary>
    public static class ResumeParserHelper
    {
        public static string ExtractTextFromFile(string filePath, out string mimeType)
        {
            mimeType = "application/octet-stream";
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return string.Empty;
            }

            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (ext == ".pdf")
            {
                mimeType = "application/pdf";
                return ExtractFallbackTextFromPdf(File.ReadAllBytes(filePath));
            }

            if (ext == ".docx")
            {
                mimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                return ExtractTextFromDocx(filePath);
            }

            if (ext == ".txt" || ext == ".md")
            {
                mimeType = "text/plain";
                return File.ReadAllText(filePath, Encoding.UTF8);
            }

            // Legacy .doc fallback: extract readable ASCII strings
            return ExtractPrintableStrings(File.ReadAllBytes(filePath));
        }

        public static string ExtractTextFromDocx(string filePath)
        {
            try
            {
                using (var archive = ZipFile.OpenRead(filePath))
                {
                    var docEntry = archive.GetEntry("word/document.xml");
                    if (docEntry == null) return string.Empty;

                    using (var stream = docEntry.Open())
                    {
                        var xdoc = XDocument.Load(stream);
                        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                        var sb = new StringBuilder();
                        foreach (var para in xdoc.Descendants(w + "p"))
                        {
                            var line = new StringBuilder();
                            foreach (var textNode in para.Descendants(w + "t"))
                            {
                                line.Append(textNode.Value);
                            }
                            string s = line.ToString().Trim();
                            if (!string.IsNullOrEmpty(s))
                            {
                                sb.AppendLine(s);
                            }
                        }
                        return sb.ToString();
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string ExtractFallbackTextFromPdf(byte[] bytes)
        {
            string raw = ExtractPrintableStrings(bytes);
            if (raw.Length > 6000)
            {
                return raw.Substring(0, 6000);
            }
            return raw;
        }

        private static string ExtractPrintableStrings(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return string.Empty;
            string ascii = Encoding.ASCII.GetString(bytes);
            var matches = Regex.Matches(ascii, @"[A-Za-z0-9@.,:;()/\-+&\s]{4,}");
            var sb = new StringBuilder();
            foreach (Match m in matches)
            {
                string val = Regex.Replace(m.Value.Trim(), @"\s+", " ");
                if (val.Length >= 4)
                {
                    sb.AppendLine(val);
                }
            }
            return sb.ToString();
        }
    }
}
