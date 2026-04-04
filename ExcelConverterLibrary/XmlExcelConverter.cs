using ExcelConverterLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ExcelConverterLibrary
{
    public class XmlExcelConverter : IExcelConverter
    {
        public string OutputFormat => "xml";

        public string Convert(string filePath)
        {
            List<Client> clients = ExcelParser.Parse(filePath);

            var serializer = new XmlSerializer(typeof(List<Client>));

            using (var writer = new StringWriter())
            {
                serializer.Serialize(writer, clients);
                return writer.ToString();
            }
        }
    }
}
