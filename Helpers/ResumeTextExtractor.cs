using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Extracts text from resume files (PDF, DOCX, DOC, TXT).
    /// Uses iTextSharp for PDF and OpenXML for DOCX.
    /// </summary>
    public static class ResumeTextExtractor
    {
        public static string ExtractText(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
            {
                return string.Empty;
            }

            string extension = System.IO.Path.GetExtension(filePath).ToLowerInvariant();

            try
            {
                switch (extension)
                {
                    case ".pdf":
                        return ExtractFromPdf(filePath);
                    case ".docx":
                        return ExtractFromDocx(filePath);
                    case ".doc":
                        return ExtractFromDoc(filePath);
                    case ".txt":
                    case ".rtf":
                        return ReadAsText(filePath);
                    default:
                        return ReadAsText(filePath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Resume extraction error for {filePath}: {ex.Message}");
                return $"[Error extracting text: {ex.Message}]";
            }
        }

        private static string ExtractFromPdf(string filePath)
        {
            try
            {
                using (var reader = new PdfReader(filePath))
                {
                    var textParts = new List<string>();
                    for (int page = 1; page <= reader.NumberOfPages; page++)
                    {
                        string pageText = PdfTextExtractor.GetTextFromPage(reader, page);
                        if (!string.IsNullOrWhiteSpace(pageText))
                        {
                            textParts.Add(pageText);
                        }
                    }

                    if (textParts.Count > 0)
                    {
                        return CleanExtractedText(string.Join(" ", textParts));
                    }
                }

                return $"[No text found in PDF: {System.IO.Path.GetFileName(filePath)}]";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PDF extraction error: {ex.Message}");
                return $"[PDF extraction failed: {ex.Message}. File: {System.IO.Path.GetFileName(filePath)}]";
            }
        }

        private static string ExtractFromDocx(string filePath)
        {
            try
            {
                using (var doc = WordprocessingDocument.Open(filePath, false))
                {
                    var body = doc.MainDocumentPart?.Document?.Body;
                    if (body == null)
                    {
                        return $"[No content found in DOCX: {System.IO.Path.GetFileName(filePath)}]";
                    }

                    // Extract text from paragraphs
                    var textParts = new List<string>();
                    foreach (var paragraph in body.Elements<Paragraph>())
                    {
                        var paragraphText = paragraph.InnerText;
                        if (!string.IsNullOrWhiteSpace(paragraphText))
                        {
                            textParts.Add(paragraphText);
                        }
                    }

                    // Extract text from tables
                    foreach (var table in body.Elements<Table>())
                    {
                        foreach (var row in table.Elements<TableRow>())
                        {
                            foreach (var cell in row.Elements<TableCell>())
                            {
                                var cellText = cell.InnerText;
                                if (!string.IsNullOrWhiteSpace(cellText))
                                {
                                    textParts.Add(cellText);
                                }
                            }
                        }
                    }

                    if (textParts.Count > 0)
                    {
                        return CleanExtractedText(string.Join(" ", textParts));
                    }

                    return $"[No text found in DOCX: {System.IO.Path.GetFileName(filePath)}]";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DOCX extraction error: {ex.Message}");
                return $"[DOCX extraction failed: {ex.Message}. File: {System.IO.Path.GetFileName(filePath)}]";
            }
        }

        private static string ExtractFromDoc(string filePath)
        {
            // Legacy .doc format - binary format, requires COM interop or specialized library
            // For now, return a clear error message
            return $"[Legacy .doc format not supported. Please convert to .docx or .pdf. File: {System.IO.Path.GetFileName(filePath)}]";
        }

        private static string ReadAsText(string filePath)
        {
            try
            {
                // Try UTF-8 first
                return System.IO.File.ReadAllText(filePath, Encoding.UTF8);
            }
            catch
            {
                try
                {
                    // Fallback to default encoding
                    return System.IO.File.ReadAllText(filePath, Encoding.Default);
                }
                catch
                {
                    return $"[Unable to read text file: {System.IO.Path.GetFileName(filePath)}]";
                }
            }
        }

        private static string CleanExtractedText(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
                return string.Empty;

            // Normalize whitespace
            var cleaned = Regex.Replace(rawText, @"\s+", " ");
            
            // Remove non-printable characters (keep common punctuation and Unicode)
            cleaned = Regex.Replace(cleaned, @"[^\x20-\x7E\u00A0-\uFFFF]", " ");
            
            // Normalize multiple spaces
            cleaned = Regex.Replace(cleaned, @"\s{2,}", " ");
            
            return cleaned.Trim();
        }
    }
}