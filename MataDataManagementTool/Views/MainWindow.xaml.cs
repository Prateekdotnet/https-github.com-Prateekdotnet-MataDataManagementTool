using MataDataManagementTool.Views;
using System.Windows;

namespace MetadataManagementTool.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenOCRView_Click(object sender, RoutedEventArgs e)
        {
            var ocrView = new OCRView();
            ocrView.Show();
        }

        private void OpenMetadataView_Click(object sender, RoutedEventArgs e)
        {
            var metadataView = new MetadataView();
            metadataView.Show();
        }

        private void OpenReportView_Click(object sender, RoutedEventArgs e)
        {
            var reportView = new ReportView();
            reportView.Show();
        }
    }
}