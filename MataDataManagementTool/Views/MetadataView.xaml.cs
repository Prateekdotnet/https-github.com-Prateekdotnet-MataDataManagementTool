using MetadataManagementTool.Data;
using MetadataManagementTool.Models;
using System.Linq;
using System.Windows;

namespace MataDataManagementTool.Views
{
    public partial class MetadataView : Window
    {
        private AppDbContext _db = new AppDbContext();
        private Document _selectedDocument;

        public MetadataView()
        {
            InitializeComponent();
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            DocumentsCombo.ItemsSource = _db.Documents.ToList();
        }

        // Add this method for ComboBox SelectionChanged
        private void DocumentsCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _selectedDocument = DocumentsCombo.SelectedItem as Document;
            if (_selectedDocument != null)
            {
                _db.Entry(_selectedDocument).Collection(d => d.Metadata).Load();
                TitleBox.Text = GetMetadataValue("Title");
                AuthorBox.Text = GetMetadataValue("Author");
                TagsBox.Text = GetMetadataValue("Tags");
            }
            else
            {
                TitleBox.Text = "";
                AuthorBox.Text = "";
                TagsBox.Text = "";
            }
        }

        // Add this method for Save button Click
        private void SaveMetadata_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDocument == null)
            {
                MessageBox.Show("Please select a document first.");
                return;
            }

            SetOrUpdateMetadata("Title", TitleBox.Text);
            SetOrUpdateMetadata("Author", AuthorBox.Text);
            SetOrUpdateMetadata("Tags", TagsBox.Text);

            _db.SaveChanges();
            MessageBox.Show("Metadata saved!");
        }

        private string GetMetadataValue(string key)
        {
            var meta = _selectedDocument?.Metadata?.FirstOrDefault(m => m.Key == key);
            return meta?.Value ?? "";
        }

        private void SetOrUpdateMetadata(string key, string value)
        {
            var meta = _selectedDocument.Metadata.FirstOrDefault(m => m.Key == key);
            if (meta != null)
            {
                meta.Value = value;
            }
            else
            {
                _selectedDocument.Metadata.Add(new Metadata { Key = key, Value = value });
            }
        }
    }
}