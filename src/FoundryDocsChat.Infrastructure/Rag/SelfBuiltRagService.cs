using FoundryDocsChat.Application.Abstractions;
using FoundryDocsChat.Application.Models;

namespace FoundryDocsChat.Infrastructure.Rag;

/// <summary>
/// Implementation B — self-built RAG: own chunk/embed/retrieve over pgvector or Azure AI Search (Phase 4).
/// Placeholder: implemented in US-010 behind the same <see cref="IRagService"/> seam so it can be
/// compared to <see cref="FoundryRagService"/> on the same eval set. See architecture §8.
/// </summary>
public class SelfBuiltRagService : IRagService
{
    public Task<DocumentRef> IngestAsync(Stream file, string fileName, CancellationToken ct) =>
        throw new NotImplementedException("Self-built ingestion is implemented in US-010 (Phase 4).");

    public Task DeleteAsync(string documentId, CancellationToken ct) =>
        throw new NotImplementedException("Self-built delete is implemented in US-010 (Phase 4).");

    public IAsyncEnumerable<AnswerChunk> AskAsync(AskRequest request, CancellationToken ct) =>
        throw new NotImplementedException("Self-built ask is implemented in US-010 (Phase 4).");
}
