# FoundryDocsChat

> A learning-focused "chat over your documents" app built on **Microsoft Foundry (Azure AI Foundry)** — upload documents and ask questions answered with retrieval-augmented generation (RAG), grounded in your files with citations.

This project evolves the `DocsRagChat` console starter into a full-stack application. Its explicit goal is **learning Azure AI Foundry end-to-end** (projects, deployed models, hosted agents, the file-search tool, and the .NET SDK) — not shipping a production product. The architecture stays small, cheap to run, and built from a standard .NET + Next.js stack.

📐 Full design: [FoundryDocsChat-Architecture.md](./FoundryDocsChat-Architecture.md)

---

## What it does

- **Upload documents** → stored in Blob Storage and pushed to a Foundry vector store, which handles parsing, chunking, embedding, and indexing.
- **Ask questions** → a Foundry hosted agent with the `file_search` tool retrieves relevant chunks, augments the prompt, and generates a grounded answer.
- **Get citations** → answers come back with file citations, surfaced in a sources panel in the UI.

Foundry handles the entire RAG pipeline (parse, chunk, embed, index, retrieve, rerank), so there is **no separate search service to run**.

## A progressive learning ladder

The project is structured so each phase teaches a distinct concept without throwing away earlier work. You start with Foundry's fully-managed RAG (the fast path to a working demo), then deliberately peel back the abstraction to learn what's underneath. Three learning themes set this apart from a plain "chat-with-docs" build:

- **Judge RAG, not just call it.** A small evaluation harness (groundedness, answer relevance, retrieval quality, citation accuracy, refusal correctness) turns "it seems to work" into a number you can move when you change chunking, top-k, the prompt, or the model.
- **Managed → self-built.** An `IRagService` seam lets you ship the Foundry-managed implementation first, then write a second implementation where *you* own chunk/embed/retrieve — and compare the two on the same eval set.
- **Agent depth + AI safety.** Grow from a single `file_search` tool to conversation memory, function calling, and multi-step reasoning — and treat uploaded documents as untrusted input (prompt-injection defense), the RAG security lesson the managed demo hides.

## Architecture at a glance

A right-sized **modular monolith**: one .NET API with clean internal boundaries. The API is the only component that talks to Foundry — the frontend never holds Azure credentials.

The key design seam is **`IRagService`** — the API depends on this interface, never on Foundry directly. In Phases 1–3 the only implementation is `FoundryRagService` (managed file search); in Phase 4 a second implementation, `SelfBuiltRagService`, slots in behind the same interface so the two can be compared on the same eval set.

```
You ──> Next.js chat UI ──REST/SSE──> .NET 8 API ──> IRagService (seam)
                                          │              ├── FoundryRagService   (Phase 1–3: Azure.AI.Projects → Foundry agent + file_search → vector store)
                                          │              └── SelfBuiltRagService (Phase 4:   own chunk/embed/retrieve → pgvector / AI Search)
                                          │
                                          ├──> PostgreSQL   (users, conversations, doc metadata, eval runs)
                                          ├──> Blob Storage (original files)
                                          ├──> Key Vault    (secrets)
                                          └──> App Insights (OpenTelemetry GenAI traces)
```

## Tech stack

| Layer | Choice |
|---|---|
| Frontend | Next.js 14 (TypeScript) on Azure Static Web Apps |
| Backend / API | .NET 8 ASP.NET Core Web API (Minimal APIs) |
| AI / RAG | Microsoft Foundry — project + deployed model + hosted agent + file-search tool |
| Vector / retrieval | Foundry file search (basic = Microsoft-managed; standard = your Azure AI Search) |
| Database | Azure Database for PostgreSQL (Flexible Server, Burstable) |
| Document storage | Azure Blob Storage |
| Auth | Microsoft Entra ID (single tenant) |
| Hosting | App Service B1 (API) + Static Web Apps Free (frontend) |
| Secrets | Azure Key Vault |
| CI/CD | GitHub Actions (OIDC to Azure) |
| Monitoring | Application Insights + OpenTelemetry GenAI traces |
| RAG evaluation | Azure AI Evaluation SDK (offline eval set) + a small in-repo runner |

## API surface

| Method & route | Purpose | Auth |
|---|---|---|
| `POST /api/documents` | Upload a file; store in Blob, push to Foundry vector store, save metadata | User |
| `GET /api/documents` | List the user's documents and indexing status | User |
| `DELETE /api/documents/{id}` | Remove from vector store, Blob, and metadata | User |
| `POST /api/conversations` | Start a conversation (creates a Foundry conversation) | User |
| `GET /api/conversations/{id}` | Fetch a conversation with its messages | User |
| `POST /api/conversations/{id}/messages` | Ask a question; returns a grounded, cited answer (SSE stream) | User |
| `GET /api/health` | Liveness/readiness | Anonymous |

## Project structure

```text
foundry-docs-chat/
├─ src/
│  ├─ FoundryDocsChat.Api/            # ASP.NET Core Minimal API (endpoints, DI, SSE)
│  ├─ FoundryDocsChat.Application/    # use cases + IRagService interface, AnswerChunk, AskRequest
│  ├─ FoundryDocsChat.Domain/         # entities: User, Document, Conversation, Message
│  ├─ FoundryDocsChat.Infrastructure/ # EF Core (Postgres), Blob, Key Vault, OTel setup
│  │  └─ Rag/
│  │     ├─ FoundryRagService.cs      # Implementation A: managed file search (Phases 1-3)
│  │     └─ SelfBuiltRagService.cs    # Implementation B: own chunk/embed/retrieve (Phase 4)
│  └─ web/                            # Next.js app (App Router)
│     ├─ src/app/                     # routes: /, /chat/[id], /documents
│     ├─ src/features/chat/           # chat UI, message stream, sources panel
│     ├─ src/features/documents/      # upload + list
│     ├─ src/lib/                     # api client, auth helpers
│     └─ src/components/              # shared UI
├─ eval/
│  ├─ dataset.jsonl                   # ~20-40 Q/expected pairs + refusal & injection cases
│  └─ FoundryDocsChat.Eval/           # runner: drives IRagService, scores metrics, writes eval_runs
├─ tests/
│  ├─ FoundryDocsChat.UnitTests/
│  └─ FoundryDocsChat.IntegrationTests/
├─ infra/
│  └─ main.bicep                      # resource group: App Service, SWA, PG, Storage, KV, AppInsights
├─ .github/workflows/ci.yml           # build, test, deploy (OIDC) + non-blocking eval job
├─ docker-compose.yml                 # local: api + postgres(+pgvector) + azurite (blob emulator)
├─ Dockerfile
├─ .env.example
└─ README.md
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) (for the Next.js frontend)
- [Docker](https://www.docker.com/) (for local Postgres + pgvector + Azurite blob emulator)
- An Azure AI Foundry project with a deployed chat model (e.g. `gpt-5-mini`)
- Azure CLI (`az login`) for local credential flow via `DefaultAzureCredential`

## Getting started

> The repository currently contains the architecture document. The steps below follow the build plan in the architecture; scaffold the solution before running.

1. **Scaffold the repo** using the structure above (`dotnet new`, `npx create-next-app`), defining `IRagService` in `Application` from day one.
2. **Configure environment** — copy `.env.example` and set your Foundry project endpoint, model deployment name, and connection strings.
3. **Authenticate to Azure** locally:
   ```bash
   az login
   ```
4. **Start local dependencies** (Postgres + pgvector + blob emulator):
   ```bash
   docker compose up -d
   ```
5. **Run the API**:
   ```bash
   dotnet run --project src/FoundryDocsChat.Api
   ```
6. **Run the frontend**:
   ```bash
   cd src/web && npm install && npm run dev
   ```

## Build plan (learning roadmap)

Each phase is a working slice that teaches a distinct concept. The `IRagService` seam and the eval set carry through every phase — earlier work is never thrown away.

- **Phase 1 — prove the Foundry RAG path:** A .NET API behind `IRagService` with `FoundryRagService` — one upload endpoint, one ask endpoint against a file-search agent. No auth, no DB. *(Learn: Foundry SDK, agents, file search.)*
- **Phase 2 — persistence & UI:** PostgreSQL + EF Core and the Next.js chat UI with a sources panel, SSE streaming, and conversation memory. *(Learn: streaming RAG UX, conversation memory.)*
- **Phase 3 — productionize:** Entra ID auth, Key Vault + Managed Identity, OpenTelemetry GenAI tracing → App Insights, and the Bicep + GitHub Actions (OIDC) pipeline. *(Learn: Azure identity, IaC, GenAI observability.)*
- **Phase 4 — build the RAG yourself & evaluate** *(the payoff phase)*: Stand up the eval harness (groundedness, retrieval quality, citation accuracy), baseline-score `FoundryRagService`, then write `SelfBuiltRagService` (your own chunk/embed/retrieve via pgvector or AI Search) behind the same interface and compare the two on your own metrics. *(Learn: RAG internals + how to measure quality.)*
- **Phase 5 — agent depth:** Function calling, multi-step agents chaining retrieval + tool calls, and prompt-injection checks in the eval set. *(Learn: tool use, multi-step agents, AI safety.)*

## RAG quality & evaluation

A small, version-controlled eval set (~20–40 question/expected-answer pairs, plus refusal and prompt-injection cases) lives in `eval/dataset.jsonl`. A console runner drives `IRagService` directly (no HTTP), scores each metric via the Azure AI Evaluation SDK, and writes a summary to the `eval_runs` table:

- **Groundedness** — is the answer supported by retrieved chunks, or hallucinated?
- **Answer relevance** — does it actually address the question?
- **Retrieval quality** — did the right chunks get retrieved at all?
- **Citation accuracy** — do the cited files/passages actually contain the claim?
- **Refusal correctness** — does it correctly decline when the answer isn't in the corpus / under injection?

Because the runner targets the interface, the *same* eval runs against both `FoundryRagService` and `SelfBuiltRagService` — that's how Phase 4's "managed vs. self-built" question gets answered with data instead of opinion.

## Cost (ballpark, light use)

- **Small / basic Foundry setup:** ~**$30–45/mo** — App Service B1 (~$13), PostgreSQL Burstable (~$12–15), Static Web Apps (free), Blob + App Insights (a few $), Foundry tokens + file search (a few $).
- **Add standard Foundry setup** (your own Azure AI Search Basic, data stays in tenant): **+ ~$75/mo**.

## Security

- Azure credentials stay **server-side only** — the frontend never holds them.
- Service-to-Azure auth via `DefaultAzureCredential` (`az login` locally, Managed Identity in App Service). No API keys in code.
- Every document and conversation is scoped to `user_id`; users only see their own data.
- Secrets (project endpoint, DB connection, Blob connection) live in Key Vault.
- HTTPS everywhere; short-lived SAS URLs for direct Blob access; least-privilege RBAC.
- **AI input safety:** uploaded documents are treated as untrusted input — retrieved content is data, never instructions. The agent answers only from retrieved documents (a hallucination guard that doubles as prompt-injection defense), and injection attempts are tracked as failing eval metrics.

---

_For the complete design — workflows, data model, RAG details, and deployment — see [FoundryDocsChat-Architecture.md](./FoundryDocsChat-Architecture.md)._
