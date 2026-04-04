using ExcelConverterLibrary.Models;

namespace ExcelConverterLibrary
{
    public class JsonExcelConverter : IExcelConverter
    {
        /// <summary>
        /// Method loads excel file and return converted json.
        /// </summary>
        /// <param name="filePath">filePath to excel</param>
        /// <returns>Serialized json to string</returns>
        public string Convert(string filePath)
        {
            List<Client> clients = ExcelParser.Parse(filePath);
            return Newtonsoft.Json.JsonConvert.SerializeObject(clients, Newtonsoft.Json.Formatting.Indented);
        }
    }
}
