namespace FoundryDocsChat.Domain.Entities;

/// <summary>A chat session. Maps to the CONVERSATIONS table (architecture §6).</summary>
public class Conversation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FoundryConversationId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }

    public User? User { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
