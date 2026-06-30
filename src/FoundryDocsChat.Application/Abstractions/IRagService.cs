using FoundryDocsChat.Application.Models;

namespace FoundryDocsChat.Application.Abstractions;

/// <summary>
/// The central design seam (architecture §4, §8). The rest of the app depends on this
/// interface and never on a concrete RAG strategy. Two implementations live behind it:
/// <c>FoundryRagService</c> (managed file search, Phases 1–3) and
/// <c>SelfBuiltRagService</c> (own chunk/embed/retrieve, Phase 4). The eval runner (§9)
/// targets this interface directly so a RAG change can be scored without going through HTTP.
/// </summary>
public interface IRagService
{
    /// <summary>Ingest a document into the RAG store (upload + index).</summary>
    Task<DocumentRef> IngestAsync(Stream file, string fileName, CancellationToken ct);

    /// <summary>Remove a document from the RAG store.</summary>
    Task DeleteAsync(string documentId, CancellationToken ct);

    /// <summary>Ask a question; streams token deltas and citation events as they arrive.</summary>
    IAsyncEnumerable<AnswerChunk> AskAsync(AskRequest request, CancellationToken ct);
}
