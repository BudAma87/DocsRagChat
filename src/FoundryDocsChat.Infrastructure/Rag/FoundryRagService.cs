using FoundryDocsChat.Application.Abstractions;
using FoundryDocsChat.Application.Models;

namespace FoundryDocsChat.Infrastructure.Rag;

/// <summary>
/// Implementation A — managed RAG via Microsoft Foundry file search (Phases 1–3).
/// Placeholder: the real Foundry SDK wiring is implemented in US-002. See architecture §8.
/// </summary>
public class FoundryRagService : IRagService
{
    public Task<DocumentRef> IngestAsync(Stream file, string fileName, CancellationToken ct) =>
        throw new NotImplementedException("Foundry ingestion is implemented in US-002 (Phase 1).");

    public Task DeleteAsync(string documentId, CancellationToken ct) =>
        throw new NotImplementedException("Foundry delete is implemented in US-002 (Phase 1).");

    public IAsyncEnumerable<AnswerChunk> AskAsync(AskRequest request, CancellationToken ct) =>
        throw new NotImplementedException("Foundry ask is implemented in US-002 (Phase 1).");
}
