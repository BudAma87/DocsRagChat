namespace FoundryDocsChat.Application.Models;

/// <summary>
/// A reference to a document that has been ingested into the RAG store.
/// Returned by <see cref="Abstractions.IRagService.IngestAsync"/>.
/// </summary>
/// <param name="DocumentId">The RAG-store identifier for the ingested document (e.g. a Foundry file id).</param>
/// <param name="FileName">The original file name.</param>
/// <param name="Status">Ingestion/indexing status (e.g. "in_progress", "completed").</param>
public record DocumentRef(string DocumentId, string FileName, string Status);
