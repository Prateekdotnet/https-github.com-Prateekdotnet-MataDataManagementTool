# MataDataManagementTool

A WPF application built with .NET 8 for managing document metadata, performing OCR on images, and exporting reports.

## Features

- **OCR Tool:** Extract text from images (supports multiple images at once).
- **Metadata Manager:** Edit and save document metadata (Title, Author, Tags).
- **Report View:** View all documents and export their data to CSV.
- **MVVM Architecture:** Clean separation of UI and logic using ViewModels and commands.

## Getting Started

### Prerequisites
[.NET 8 SDK]
DataBase - SQL Server 
Visual Studio 2022

### Setup

1. **Clone the repository:**
   ```sh
   git clone <your-repo-url>
   cd MataDataManagementTool
   ```
2. **Restore NuGet packages:**
   ```sh
   dotnet restore
   ```
3. **Apply database migrations:**
   - Using Visual Studio: Open the Package Manager Console and run:
     
     Update-Database
     
4. **Build and run the application:**
   ```sh
   dotnet build
   dotnet run --project MataDataManagementTool/MataDataManagementTool.csproj
   ```

## Usage

- **Main Window:** Choose to open the OCR Tool, Metadata Manager, or Report View.
- **OCR Tool:** Select one or more images, run OCR, view results, and save to the database as needed.
- **Metadata Manager:** Select a document, view/edit its Title, Author, and Tags, and save changes.
- **Report View:** View all documents and export their data to a CSV file.

## Project Structure

- `Views/` - WPF XAML UI files for each window.
- `ViewModels/` - MVVM ViewModel classes and command logic.
- `Models/` - Entity classes for EF Core.
- `Data/` - Database context and configuration.
- `Services/` - Business logic and helper services.

## Database Schema

- **Document:** Stores file info and OCR results.
- **Metadata:** Stores key-value metadata for each document (linked by `DocumentId`).

## Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

## License

MIT

## Author

Prateek Gupta
contact-: prateek2013gupta@gmail.com
