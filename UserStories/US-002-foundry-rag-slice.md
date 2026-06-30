# US-002 — Prove the Foundry RAG path (upload + ask over HTTP)

**Phase:** 1
**Status:** ⬜ To do

## Story

**As a** learner,
**I want** a .NET API behind `IRagService` with a working `FoundryRagService`, exposing one endpoint to upload a document and one to ask a question,
**so that** I can upload a doc and get a grounded, cited answer over HTTP — proving the managed Foundry RAG path end-to-end.

## Acceptance criteria

- [ ] `POST /api/documents` uploads a file to a Foundry vector store and reports indexing status.
- [ ] `POST /api/conversations/{id}/messages` asks a question against a `file_search` agent and returns a grounded answer with file citations.
- [ ] `GET /api/health` returns healthy.
- [ ] `FoundryRagService` uses the current Foundry .NET SDK (`Azure.AI.Extensions.OpenAI` for file search / `Azure.AI.Projects` for agent admin) with `DefaultAzureCredential`.
- [ ] No auth and no database yet (in-memory or transient state is fine).

## Tasks

- [ ] Add Foundry SDK packages and configuration (project endpoint, model deployment name) via `appsettings`/env.
- [ ] Implement `IngestAsync`: upload file → add to vector store → poll until `completed`.
- [ ] Implement `AskAsync`: create response against the file-search agent; stream tokens + citation events as `AnswerChunk`.
- [ ] Wire minimal-API endpoints and DI.
- [ ] Manual test against a real Foundry project.

## Definition of done

You can upload a document and receive a grounded, cited answer over HTTP. *(Architecture §14, Phase 1.)*

## Completion notes

_Filled in when done._
