using MetadataManagementTool.Models;
using MetadataManagementTool.Data;

namespace MetadataManagementTool.Services
{
    public class DatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService()
        {
            _context = new AppDbContext();
        }

        public void SaveDocument(Document doc)
        {
            _context.Documents.Add(doc);
            _context.SaveChanges();
        }

        public List<Document> GetAllDocuments()
        {
            return _context.Documents.ToList();
        }
    }
}
