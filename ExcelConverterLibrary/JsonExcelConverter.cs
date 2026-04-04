using ExcelConverterLibrary.Models;

namespace ExcelConverterLibrary
{
    public class JsonExcelConverter : IExcelConverter
    {
        public string OutputFormat => "json";

        public string Convert(string filePath)
        {
            List<Client> clients = ExcelParser.Parse(filePath);
            return Newtonsoft.Json.JsonConvert.SerializeObject(clients, Newtonsoft.Json.Formatting.Indented);
        }
    }
}
