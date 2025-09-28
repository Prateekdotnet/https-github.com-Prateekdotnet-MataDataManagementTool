using System.Linq;
using System.Windows;
using MetadataManagementTool.Data;
using MetadataManagementTool.Models;
using System.IO;

namespace MetadataManagementTool.Views
{
    public partial class ReportView : Window
    {
        private readonly AppDbContext _db;

        public ReportView()
        {
            InitializeComponent();
            _db = new AppDbContext();
            LoadReports();
        }

        private void LoadReports()
        {
            ReportGrid.ItemsSource = _db.Documents.ToList();
        }

        private void ExportToCsv_Click(object sender, RoutedEventArgs e)
        {
            var docs = _db.Documents.ToList();
            using (var writer = new StreamWriter("Report.csv"))
            {
                writer.WriteLine("Id,FileName,FilePath,ExtractedText");
                foreach (var d in docs)
                {
                    writer.WriteLine($"{d.Id},\"{d.FileName}\",\"{d.FilePath}\",\"{d.ExtractedText}\"");
                }
            }
            MessageBox.Show("Report exported to Report.csv");
        }
    }
}
