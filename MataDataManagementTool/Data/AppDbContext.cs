using Microsoft.EntityFrameworkCore;
using MetadataManagementTool.Models;

namespace MetadataManagementTool.Data

{
    public class AppDbContext : DbContext
    {
        public DbSet<Document> Documents { get; set; }
        public DbSet<Metadata> Metadata { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=LAPTOP-SGQB3RCB;Database=MetadataDB;Trusted_Connection=True;TrustServerCertificate=True");

        }
    }
}
