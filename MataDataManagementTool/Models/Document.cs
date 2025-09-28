public class Document
{
    public int Id { get; set; }
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public string? ExtractedText { get; set; }
    public string? OCRText { get; set; }
    public List<Metadata> Metadata { get; set; } = new List<Metadata>();
}

public class Metadata
{
    public int Id { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public int DocumentId { get; set; }
    public Document Document { get; set; }
}