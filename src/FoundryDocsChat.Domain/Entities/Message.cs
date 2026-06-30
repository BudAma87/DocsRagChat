namespace FoundryDocsChat.Domain.Entities;

/// <summary>A single turn in a conversation. Maps to the MESSAGES table (architecture §6).</summary>
public class Message
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }

    /// <summary>"user" or "assistant".</summary>
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    /// <summary>Citation payload as JSON (jsonb in Postgres).</summary>
    public string? Citations { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Conversation? Conversation { get; set; }
}
