namespace FoundryDocsChat.Application.Models;

/// <summary>
/// A request to ask a question against the RAG store within a conversation.
/// </summary>
/// <param name="ConversationId">The conversation this question belongs to.</param>
/// <param name="Question">The user's question.</param>
public record AskRequest(string ConversationId, string Question);
