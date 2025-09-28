using MetadataManagementTool.Models;

namespace MetadataManagementTool.ViewModels
{
    public class MetadataViewModel : BaseViewModel
    {
        private Metadata _metadata;
        public Metadata Metadata
        {
            get => _metadata;
            set { _metadata = value; OnPropertyChanged(nameof(Metadata)); }
        }

        public MetadataViewModel(Metadata metadata)
        {
            Metadata = metadata;
        }
    }
}
