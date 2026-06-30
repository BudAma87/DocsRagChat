# US-001 — Project setup & solution scaffold

**Phase:** Setup
**Status:** ✅ Done

## Story

**As a** developer starting the FoundryDocsChat learning project,
**I want** a buildable .NET solution skeleton that matches the architecture's project structure and defines the `IRagService` seam from day one,
**so that** every later phase has a clean place to add code without restructuring.

## Acceptance criteria

- [x] A solution (`FoundryDocsChat.sln`) ties together the projects from architecture §13.
- [x] Clean-architecture project layout exists under `src/`: `Api`, `Application`, `Domain`, `Infrastructure` (with a `Rag/` folder).
- [x] The `IRagService` interface and its DTOs (`AnswerChunk`, `AskRequest`, `DocumentRef`) live in `Application` from day one.
- [x] Domain entities exist: `User`, `Document`, `Conversation`, `Message`, `EvalRun`.
- [x] Placeholder RAG implementations exist: `Infrastructure/Rag/FoundryRagService.cs`, `SelfBuiltRagService.cs` (both implement `IRagService`).
- [x] Eval runner project exists at `eval/FoundryDocsChat.Eval`.
- [x] Test projects exist: `tests/FoundryDocsChat.UnitTests`, `tests/FoundryDocsChat.IntegrationTests`.
- [x] Supporting repo files exist: `.gitignore`, `.env.example`, `docker-compose.yml`, `Dockerfile`, `global.json`.
- [x] `dotnet build` succeeds for the whole solution.

## Tasks

- [x] Pin the SDK to .NET 8 with `global.json` (matches architecture's .NET 8 target).
- [x] Create the solution and `src/` projects; wire project references (Domain ← Application ← Infrastructure ← Api).
- [x] Add `Application/Abstractions/IRagService.cs` + `Application/Models/{AnswerChunk,AskRequest,DocumentRef}.cs`.
- [x] Add `Domain/Entities/*`.
- [x] Add `Infrastructure/Rag/{FoundryRagService,SelfBuiltRagService}.cs` placeholders.
- [x] Create `eval/` and `tests/` projects and references.
- [x] Add `.gitignore`, `.env.example`, `docker-compose.yml`, `Dockerfile`, `Directory.Build.props`.
- [x] Run `dotnet build` and confirm success.

## Out of scope (deferred)

- **Next.js `web/` app** → deferred to **US-004** (Phase 2 UI). Not needed for Phase 1, which is API-only, and the frontend belongs with the streaming-UI work.
- Real Foundry SDK wiring → **US-002**. The RAG services are compiling placeholders that throw `NotImplementedException`.

## Completion notes

**Completed 2026-06-29.**

- SDK pinned to **.NET 8** via `global.json` (8.0.422); all projects target `net8.0`.
- Solution `FoundryDocsChat.sln` created with 7 projects and clean-architecture references:
  - `Domain` ← `Application` ← `Infrastructure` ← `Api`
  - `Eval` → `Application` + `Infrastructure`; `UnitTests` → `Application` + `Domain`; `IntegrationTests` → `Api`.
- `IRagService` seam + DTOs (`AnswerChunk`, `AskRequest`, `DocumentRef`) added to `Application`.
- Domain entities added: `User`, `Document`, `Conversation`, `Message`, `EvalRun` (match §6 data model).
- RAG placeholders added: `Infrastructure/Rag/FoundryRagService.cs`, `SelfBuiltRagService.cs` (both implement `IRagService`, throw `NotImplementedException` with the owning story noted).
- `Api/Program.cs` reduced to a clean minimal API: `GET /api/health` + `IRagService` DI registration; remaining endpoints stubbed as comments for US-002.
- Supporting files added: `.gitignore`, `.env.example`, `docker-compose.yml` (Postgres+pgvector, Azurite), `Dockerfile` (multi-stage net8), `Directory.Build.props`.

**Verification:** `dotnet build FoundryDocsChat.sln` → **Build succeeded, 0 warnings, 0 errors** (all 7 projects).

**Deferred as planned:** Next.js `web/` app → US-004; real Foundry SDK wiring → US-002.

**Note for later phases:** environment has .NET 8 _and_ .NET 9 SDKs; `global.json` keeps the build on .NET 8 to match the architecture. (If the .NET 10 / Aspire modernization is adopted later, revisit this and `Dockerfile`/runtime images.)
