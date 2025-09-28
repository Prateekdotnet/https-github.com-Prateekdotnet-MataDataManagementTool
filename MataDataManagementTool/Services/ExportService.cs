using MetadataManagementTool.Models;
using Newtonsoft.Json;
using CsvHelper;
using System.Globalization;
using System.IO;
using System.Collections.Generic;

namespace MetadataManagementTool.Services
{
    public class ExportService
    {
        public void ExportToJson(List<Document> documents, string path)
        {
            var json = JsonConvert.SerializeObject(documents, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        public void ExportToCsv(List<Document> documents, string path)
        {
            using var writer = new StreamWriter(path);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(documents);
        }
    }
}
