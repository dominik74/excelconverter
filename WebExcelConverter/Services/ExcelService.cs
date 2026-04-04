using System;
using System.IO;
using ExcelConverterLibrary;
using ExcelToJsonWeb.Helpers;
using WebExcelConverter.Helpers;

namespace WebExcelConverter.Services
{
    public class ExcelService
    {
        private readonly IEnumerable<IExcelConverter> _converters;

        public ExcelService(IEnumerable<IExcelConverter> converters)
        {
            _converters = converters;
        }

        /// <summary>
        /// Converts Excel file to the specified file format using the library
        /// </summary>
        /// <param name="fileStream">Stream with Excel file</param>
        /// <param name="originalFileName">Original file name</param>
        /// <param name="outputFormat">Output format (output file extension)</param>
        /// <returns></returns>
        public string Convert(Stream fileStream, string originalFileName, string outputFormat)
        {
            string tempFilePath = FileHelper.SaveUploadedFile(fileStream);

            try
            {
                var converter = _converters.FirstOrDefault(c => c.OutputFormat == outputFormat);

                if (converter == null)
                {
                    throw new Exception("Converter for the specified output format not found");
                }

                string result = converter.Convert(tempFilePath);
                string outputPath = FileHelper.GetOutputPath(originalFileName, outputFormat);
                File.WriteAllText(outputPath, result);
                return outputPath;
            }
            finally
            {
                try
                {
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Warning: Could not delete temp file {tempFilePath}. Error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Returns all supported output formats
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetAllOutputFormats()
        {
            return _converters.Select(c => c.OutputFormat).ToList();
        }
    }
}

