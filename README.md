# Metadata Management Tool (WPF + OCR + EF Core)

This project is a WPF desktop application built with C# (.NET, EF Core, WPF) that allows users to:

- Extract text from images using Tesseract OCR.
- Store extracted text and metadata into a SQL Server database.
- View and manage documents with their metadata.
- Generate and export reports of stored documents.

---

## Features-:

# 1. OCR Extraction
- Select an image (`.png`, `.jpg`, `.jpeg`) and run OCR.
- Extracted text is displayed in the UI and can be saved in the database.

# 2. Metadata Management
- Store metadata such as title, author, and keywords.
- Associate metadata with documents.
- Easily edit or view stored metadata.

# Database Integration
- SQL Server with Entity Framework Core.
- Tables:
  - Documents → stores file details & OCR text.
  - Metadata - stores metadata linked to documents.
- Automatic database creation via EnsureCreated();.

# Reporting
- Generate a tabular report of stored documents.
- Export report to .csv for external use.

# Tech Stack
- Frontend (UI): WPF (.xaml)
- Backend (Logic): C# (.NET 6 / .NET Framework depending on setup)
- Database:SQL Server (LocalDB by default)
- ORM: Entity Framework Core
- OCR Engine: Tesseract OCR (tessdata with eng.traineddata)

# Project Structure
/MetadataManagementTool
/Views
MainWindow.xaml
OCRView.xaml
MetadataView.xaml
ReportView.xaml
/ViewModels
BaseViewModel.cs
RealyCommand.cs
MainViewModel.cs
OCRViewModel.cs
MetadataViewModel.cs
ReportViewModel.cs
/Models
Document.cs
Metadata.cs
/Services
DatabaseService.cs
OCRService.cs
/Data
AppDbContext.cs
/App.xaml
/Documentation.md (couldnot add in repo because of ide issue.)
/MainWindow.xaml (couldnot add in repo because of ide issue.)

-----------------------------------------------------------------
# How to Run

1. Clone the repository or copy the source files.
2. Open the solution in Visual Studio.
3. Make sure you have:
   - SQL Server LocalDB installed.
   - *Entity Framework Core* NuGet packages installed.
   - *Tesseract OCR* NuGet package installed.
4. Download "eng.traineddata" from Tesseract GitHub and place it in:

5. Press **F5* (Run).  
6. From MainWindow:
- Open OCR Tool -select an image → extract and save text.
- Open Metadata Tool = add metadata to documents.
- Open Reports - view/export reports.

---

# Flow of the Project

Here’s how a successful operation works step by step:

1. **OCR Step**
- User selects an image.
- `OCRService` uses Tesseract to extract text.
- Extracted text is shown in `OCRView`.

2. **Database Save**
- User clicks **Save Document**.
- A new "Document" entry is created with:
  - File name
  - File path
  - Extracted text (OCRText)
- EF Core runs "INSERT" query:
  **sql
  INSERT INTO Documents (FileName, FilePath, OCRText) VALUES (...);
  

3. # Metadata Step
- User opens MetadataView.
- Selects a saved document.
- Enters metadata (key, value).
- EF Core runs `INSERT` query:
  ```sql
  INSERT INTO Metadata (DocumentId, Key, Value) VALUES (...);
  ```

4. # Report Step
- User navigates to ReportView.
- EF Core runs a JOIN query to fetch all documents with metadata:
  **sql**
  SELECT d.Id, d.FileName, d.OCRText, m.Key, m.Value
  FROM Documents d
  LEFT JOIN Metadata m ON d.Id = m.DocumentId;
- Data is shown in a grid.
- User can export to CSV.

---

# Example Workflow

1. User selects "Screenshot 2024-05-04 130355.png" in OCRView.  
2. OCR extracts "twxt" → saved in "Documents" table.  
3. User adds metadata: Key=Type, Value=whatever.  
4. Report shows the document with extracted text and metadata.  
5. Export report to CSV.
---
# Oevrall Structure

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

3. **Apply database migrations:**
     
     Update-Database
   
     
5. **Build and run the application:**
   dotnet build
   dotnet run --project MataDataManagementTool/MataDataManagementTool.csproj

## Usage

- **Main Window:** Choose to open the OCR Tool, Metadata Manager, or Report View.
- **OCR Tool:** Select one or more images, run OCR, view results, and save to the database as needed.
- **Metadata Manager:** Select a document, view/edit its Title, Author, and Tags, and save changes.
- **Report View:** View all documents and export their data to a CSV file.

## Project Structure

- Views/ - WPF XAML UI files for each window.
- ViewModels/ - MVVM ViewModel classes and command logic.
- Models/ - Entity classes for EF Core.
- Data/ - Database context and configuration.
- Services/ - Business logic and helper services.

## Database Schema

- **Document:** Stores file info and OCR results.
- **Metadata:** Stores key-value metadata for each document (linked by `DocumentId`).


# Developer
**Prateek Gupta**  
ASP.NET | WPF | Web API | C# Developer (1 year experience)
contact-: prateek2013gupta@gmail.com

**Note**
i'm naive and still learning because it is the only thing which refrain you from stress.
