using System;
using System.Drawing;
using Tesseract;

namespace MetadataManagementTool.Services
{
    public class OCRService
    {
        public string ExtractText(string imagePath)
        {
            try
            {
                using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(imagePath))
                    {
                        using (var page = engine.Process(img))
                        {
                            return page.GetText();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Error running OCR: {ex.Message}";
            }

        }
    }
}
