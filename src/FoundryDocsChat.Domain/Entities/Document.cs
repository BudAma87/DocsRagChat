namespace FoundryDocsChat.Domain.Entities;

/// <summary>Metadata for an uploaded document. Maps to the DOCUMENTS table (architecture §6).</summary>
/// <remarks>The original file lives in Blob Storage; the vectors live in the Foundry vector store.</remarks>
public class Document
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string BlobUri { get; set; } = string.Empty;
    public string FoundryFileId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? IndexedAt { get; set; }

    public User? User { get; set; }
}
