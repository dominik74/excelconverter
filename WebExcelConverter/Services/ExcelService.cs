using System;
using System.IO;
using ExcelConverterLibrary;
using ExcelToJsonWeb.Helpers;
using WebExcelConverter.Helpers;

namespace WebExcelConverter.Services
{
    public class ExcelService
    {
        private readonly IExcelConverter _jsonConverter;
        private readonly IExcelConverter _xmlConverter;

        public ExcelService()
        {
            _jsonConverter = new JsonExcelConverter();
            _xmlConverter = new XmlExcelConverter();
        }

        /// <summary>
        /// Converts Excel to JSON using the library
        /// </summary>
        /// <param name="fileStream">Stream with Excel file</param>
        /// <param name="originalFileName">Original file name</param>
        /// <returns></returns>
        public string ConvertExcelToJson(Stream fileStream, string originalFileName)
        {
            string tempFilePath = FileHelper.SaveUploadedFile(fileStream);

            try
            {
                string jsonResult = _jsonConverter.Convert(tempFilePath);
                string outputPath = FileHelper.GetJsonOutputPath(originalFileName);
                File.WriteAllText(outputPath, jsonResult);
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
        /// Converts Excel to XML using the library
        /// </summary>
        /// <param name="fileStream">Stream with Excel file</param>
        /// <param name="originalFileName">Original file name</param>
        /// <returns></returns>
        public string ConvertExcelToXml(Stream fileStream, string originalFileName)
        {
            string tempFilePath = FileHelper.SaveUploadedFile(fileStream);

            try
            {
                string xmlResult = _xmlConverter.Convert(tempFilePath);
                string outputPath = FileHelper.GetXmlOutputPath(originalFileName);
                File.WriteAllText(outputPath, xmlResult);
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
    }
}

