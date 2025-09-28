namespace MetadataManagementTool.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        public int TotalDocuments { get; set; } = 2;
        public int OCRCompleted { get; set; } = 1;
        public int MetadataCompleted { get; set; } = 1;
    }
}
