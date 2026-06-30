namespace FoundryDocsChat.Application.Models;

/// <summary>
/// The kind of payload an <see cref="AnswerChunk"/> carries while streaming an answer.
/// </summary>
public enum AnswerChunkKind
{
    /// <summary>A token delta to append to the streaming answer text.</summary>
    Token,

    /// <summary>A citation event referencing a source document.</summary>
    Citation
}

/// <summary>
/// A single streamed unit of an answer: either a token delta or a citation event.
/// The SSE endpoint forwards these to the UI (token deltas grow the answer; citations
/// populate the sources panel).
/// </summary>
/// <param name="Kind">Whether this chunk is a token delta or a citation.</param>
/// <param name="Text">Token text, when <see cref="Kind"/> is <see cref="AnswerChunkKind.Token"/>.</param>
/// <param name="DocumentId">Cited document id, when <see cref="Kind"/> is <see cref="AnswerChunkKind.Citation"/>.</param>
/// <param name="Quote">The cited passage, when available.</param>
public record AnswerChunk(
    AnswerChunkKind Kind,
    string? Text = null,
    string? DocumentId = null,
    string? Quote = null)
{
    public static AnswerChunk FromToken(string text) => new(AnswerChunkKind.Token, Text: text);

    public static AnswerChunk FromCitation(string documentId, string? quote = null) =>
        new(AnswerChunkKind.Citation, DocumentId: documentId, Quote: quote);
}
