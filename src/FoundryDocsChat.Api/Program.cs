using FoundryDocsChat.Application.Abstractions;
using FoundryDocsChat.Infrastructure.Rag;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// IRagService seam (architecture §4, §8). Phases 1–3 use the managed Foundry implementation.
// US-010 (Phase 4) adds SelfBuiltRagService behind the same interface, selectable via config.
builder.Services.AddScoped<IRagService, FoundryRagService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// GET /api/health — liveness/readiness (anonymous). Architecture §7.
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy" }))
   .WithName("Health");

// Document and conversation endpoints (architecture §7) are added in US-002 (Phase 1):
//   POST   /api/documents
//   GET    /api/documents
//   DELETE /api/documents/{id}
//   POST   /api/conversations
//   GET    /api/conversations/{id}
//   POST   /api/conversations/{id}/messages   (SSE stream)

app.Run();

// Exposed for WebApplicationFactory in integration tests (US-002+).
public partial class Program { }
