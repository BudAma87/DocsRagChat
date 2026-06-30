namespace FoundryDocsChat.Domain.Entities;

/// <summary>
/// One evaluation run. Maps to the EVAL_RUNS table (architecture §6, §9). Standalone — not
/// linked to users — it records which RAG implementation was scored, the code version, and
/// the metrics JSON, so quality can be charted over time and implementations compared.
/// </summary>
public class EvalRun
{
    public Guid Id { get; set; }

    /// <summary>"foundry" or "self_built".</summary>
    public string RagImpl { get; set; } = string.Empty;
    public string CommitSha { get; set; } = string.Empty;

    /// <summary>Scored metrics as JSON (jsonb in Postgres).</summary>
    public string Metrics { get; set; } = "{}";
    public int DatasetSize { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
