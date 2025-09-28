using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Win32;
using Tesseract;
using System.IO;
using System.Windows;
using MetadataManagementTool.Models;
using MetadataManagementTool.Services;

namespace MetadataManagementTool.ViewModels
{
    public class OCRViewModel : INotifyPropertyChanged
    {
        private string _ocrResult;
        private string _selectedFile;
        private readonly DatabaseService _dbService;

        public string OCRResult
        {
            get => _ocrResult;
            set { _ocrResult = value; OnPropertyChanged(); }
        }

        public ICommand SelectFileCommand { get; }
        public ICommand RunOCRCommand { get; }

        public OCRViewModel()
        {
            _dbService = new DatabaseService();
            SelectFileCommand = new RelayCommand(SelectFile);
            RunOCRCommand = new RelayCommand(RunOCR, () => !string.IsNullOrEmpty(_selectedFile));
        }

        private void SelectFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg)|*.png;*.jpg|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedFile = openFileDialog.FileName;
                MessageBox.Show($"Selected: {_selectedFile}");
            }
        }

        private void RunOCR()
        {
            if (string.IsNullOrEmpty(_selectedFile))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }

            try
            {
                OCRResult = RunOcr(_selectedFile);

                var doc = new Document
                {
                    FileName = Path.GetFileName(_selectedFile),
                    FilePath = _selectedFile,
                    ExtractedText = OCRResult
                };

                _dbService.SaveDocument(doc);
                MessageBox.Show("OCR result saved to database!");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error during OCR: " + ex.Message);
            }
        }

        private string RunOcr(string filePath)
        {
            using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
            using (var img = Pix.LoadFromFile(filePath))
            using (var page = engine.Process(img))
            {
                return page.GetText();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}