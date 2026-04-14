using System;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OxmlColor = DocumentFormat.OpenXml.Wordprocessing.Color;

namespace SpeechToWordApp
{
    internal static class WordFileService
    {
        public static void CreateWordFile(string filePath, string text)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("ไม่ได้ระบุพาธไฟล์", nameof(filePath));

            if (string.IsNullOrEmpty(text))
                throw new ArgumentException("ไม่มีข้อความสำหรับบันทึก", nameof(text));

            using WordprocessingDocument wordDoc = WordprocessingDocument.Create(
                filePath,
                WordprocessingDocumentType.Document
            );

            MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
            mainPart.Document = BuildDocument(text);
            mainPart.Document.Save();
        }

        private static Document BuildDocument(string text)
        {
            Body body = new Body();

            // Header paragraph: timestamp
            Paragraph headerParagraph = new Paragraph(
                new ParagraphProperties(
                    new Justification { Val = JustificationValues.Right }
                ),
                new Run(
                    new RunProperties(
                        new OxmlColor { Val = "808080" },
                        new FontSize { Val = "18" }
                    ),
                    new Text($"บันทึกเมื่อ: {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                )
            );
            body.Append(headerParagraph);

            // Horizontal rule via border on a blank paragraph
            Paragraph separatorParagraph = new Paragraph(
                new ParagraphProperties(
                    new ParagraphBorders(
                        new BottomBorder
                        {
                            Val = BorderValues.Single,
                            Size = 6,
                            Color = "AAAAAA"
                        }
                    ),
                    new SpacingBetweenLines { After = "120" }
                )
            );
            body.Append(separatorParagraph);

            // Content: split by newlines to preserve line breaks
            string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                Paragraph paragraph = new Paragraph(
                    new ParagraphProperties(
                        new SpacingBetweenLines
                        {
                            Line = "360",
                            LineRule = LineSpacingRuleValues.Auto,
                            After = "120"
                        }
                    ),
                    new Run(
                        new RunProperties(
                            new RunFonts
                            {
                                Ascii = "TH Sarabun New",
                                EastAsia = "TH Sarabun New",
                                ComplexScript = "TH Sarabun New"
                            },
                            new FontSize { Val = "28" },
                            new FontSizeComplexScript { Val = "28" }
                        ),
                        new Text(line) { Space = SpaceProcessingModeValues.Preserve }
                    )
                );
                body.Append(paragraph);
            }

            return new Document(body);
        }
    }
}
