# US-004 — Next.js chat UI + SSE streaming + sources panel

**Phase:** 2
**Status:** ⬜ To do

## Story

**As a** user,
**I want** a Next.js chat UI that streams answers token-by-token and shows a sources panel with citations,
**so that** chatting with my documents feels responsive and I can see where answers came from.

## Acceptance criteria

- [ ] `src/web/` Next.js (App Router, TypeScript) app scaffolded per architecture §13 (routes `/`, `/chat/[id]`, `/documents`; feature folders for chat and documents).
- [ ] Chat view streams answers over SSE (token deltas from `AnswerChunk`).
- [ ] Citation events render in a sources panel beside the answer.
- [ ] Document upload + list view works against the API.

## Tasks

- [ ] `npx create-next-app` into `src/web` (this is the deferred scaffold from US-001).
- [ ] Build the API client + SSE consumer in `src/lib`.
- [ ] Build `features/chat` (message stream, sources panel) and `features/documents` (upload + list).
- [ ] Confirm end-to-end streaming with the API.

## Definition of done

A multi-turn chat streams answers with a working sources panel. *(Architecture §14 Phase 2.)*

## Completion notes

_Filled in when done._
