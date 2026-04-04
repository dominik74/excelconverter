namespace ExcelConverterLibrary
{
    public interface IExcelConverter
    {
        /// <summary>
        /// The output format of the converter. This is the file extension of the generated output file.
        /// </summary>
        string OutputFormat { get; }

        /// <summary>
        /// Loads Excel file, and returns converted file in a target format.
        /// </summary>
        /// <param name="filePath">File path to Excel file</param>
        /// <returns>Converted file serialized to string</returns>
        string Convert(string filePath);
    }
}
