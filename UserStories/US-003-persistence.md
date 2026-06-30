# US-003 — Persistence (PostgreSQL + EF Core)

**Phase:** 2
**Status:** ⬜ To do

## Story

**As a** learner,
**I want** PostgreSQL + EF Core holding users, conversations, messages, and document metadata,
**so that** chats and documents survive restarts and are scoped to a user.

## Acceptance criteria

- [ ] EF Core `DbContext` maps the §6 data model: `USERS`, `DOCUMENTS`, `CONVERSATIONS`, `MESSAGES`, `EVAL_RUNS`.
- [ ] Migrations create the schema; `docker compose up` provides local Postgres (+ pgvector).
- [ ] Document metadata and conversation turns persist through the API.
- [ ] Vectors are **not** stored in Postgres (they live in the Foundry vector store).

## Tasks

- [ ] Add `Npgsql.EntityFrameworkCore.PostgreSQL` and configure the `DbContext` in `Infrastructure`.
- [ ] Define entity configurations and create the initial migration.
- [ ] Persist document metadata on ingest and message turns on ask.
- [ ] Connection string via configuration / Key Vault placeholder.

## Definition of done

Document metadata and conversation turns persist in Postgres across restarts. *(Architecture §6, §14 Phase 2.)*

## Completion notes

_Filled in when done._
