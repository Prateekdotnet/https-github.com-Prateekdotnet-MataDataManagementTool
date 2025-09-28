using MetadataManagementTool.ViewModels;
using System.Windows;

namespace MetadataManagementTool.Views
{
    public partial class OCRView : Window
    {
        public OCRView()
        {
            InitializeComponent();
            DataContext = new OCRViewModel();
        }
    }
}