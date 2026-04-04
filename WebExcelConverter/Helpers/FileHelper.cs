using System;
using System.IO;
using ExcelToJsonWeb.Helpers;

namespace WebExcelConverter.Helpers
{
    public static class FileHelper
    {
        /// <summary>
        /// Method saves uploaded excel file
        /// </summary>
        /// <param name="fileStream">Stream with excel</param>
        /// <returns>Path to saved file</returns>
        public static string SaveUploadedFile(Stream fileStream)
        {
            string tempFilePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + Constants.ExcelFileExtension);

            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                fileStream.CopyTo(stream);
            }

            return tempFilePath;
        }

        /// <summary>
        /// Composes the output path.
        /// </summary>
        /// <param name="originalFileName">Original file name</param>
        /// <param name="outputExt">Output file extension</param>
        /// <returns></returns>
        public static string GetOutputPath(string originalFileName, string outputExt)
        {
            string outputFileName = Path.GetFileNameWithoutExtension(originalFileName) + "." + outputExt;
            return Path.Combine(Path.GetTempPath(), outputFileName);
        }
    }
}

