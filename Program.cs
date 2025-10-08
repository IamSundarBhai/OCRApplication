using System;
using System.IO;
using IronOcr;
 
class Program
{
    static void Main()
    {
        try
        {
            // 1) SET the license (don’t only validate)
            // Prefer an environment variable in real apps
            const string licenseKey = "YOUR-LICENSE-OR-TRIAL-KEY";
            IronOcr.License.LicenseKey = licenseKey;
 
            // Optional: also check validity for a friendly message
            if (!IronOcr.License.IsValidLicense(licenseKey))
            {
                Console.WriteLine("License is invalid or expired. Please verify your IronOCR key.");
                return;
            }
 
            // 2) Validate input file
            var path = @"D:\D Folder\Sample OCR Text\Demo 1 OCR Image.png";
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                return;
            }
 
            Console.WriteLine("OCR Starting here !! " + DateTime.Now);
 
            // 3) Dispose resources properly
            using var ocr = new IronTesseract();
            using var input = new OcrInput(path);
 
            // Optional preprocessing to improve accuracy on scans
            // input.DeNoise();
            // input.DeSkew();
 
            var result = ocr.Read(input);
            Console.WriteLine("OCR Completes here !! " + DateTime.Now);
 
            var text = result.Text;
            if (!string.IsNullOrWhiteSpace(text))
                Console.WriteLine(text);
            else
                Console.WriteLine("Seems OCR Text is NULL");
        }
        catch (UnauthorizedAccessException uae)
        {
            Console.WriteLine("Permission error reading the file or folder.");
            Console.WriteLine(uae.Message);
        }
        catch (FileNotFoundException fnf)
        {
            Console.WriteLine("The specified file was not found.");
            Console.WriteLine(fnf.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error during OCR:");
            Console.WriteLine(ex.Message);
        }
    }
}
