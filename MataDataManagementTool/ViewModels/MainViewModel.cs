using System.Collections.ObjectModel;
using System.Linq;
using MetadataManagementTool.Models;
using MetadataManagementTool.Data;

namespace MetadataManagementTool.ViewModels
{
    public class MainViewModel
    {
        private readonly AppDbContext _db;

        public ObservableCollection<Document> Documents { get; set; }

        public MainViewModel()
        {
            _db = new AppDbContext();

            try
            {
                //load documents from database
                var docs = _db.Documents.ToList();
                Documents = new ObservableCollection<Document>(docs);
            }
            catch (System.Exception ex)
            {
                // its Prevent crash if db query fails
                Documents = new ObservableCollection<Document>();
                System.Diagnostics.Debug.WriteLine("Database error: " + ex.Message);
            }
        }
    }
}
