# US-010 — SelfBuiltRagService + managed-vs-self-built comparison

**Phase:** 4 *(the payoff phase)*
**Status:** ⬜ To do

## Story

**As a** learner,
**I want** to build the RAG pipeline myself behind the same `IRagService` interface and compare it to Foundry's on the same eval set,
**so that** I learn what each managed knob does and can settle the managed-vs-self-built trade-off with data, not opinion.

## Acceptance criteria

- [ ] `SelfBuiltRagService` implements chunk → embed (`text-embedding-3-large`) → store (pgvector or Azure AI Search) → retrieve top-k → build prompt → call chat model.
- [ ] It plugs in behind `IRagService` with no changes to the API or eval runner.
- [ ] The same eval (US-009) runs against both implementations.
- [ ] A comparison table shows groundedness, retrieval quality, citation accuracy, and cost for each.

## Tasks

- [ ] Implement the self-built pipeline; store vectors in pgvector.
- [ ] Register it behind `IRagService` (config toggle).
- [ ] Run the eval against both; produce the comparison table.

## Definition of done

You can show a "managed vs. self-built" table on your own metrics and explain the trade-off from data. *(Architecture §8 Impl B, §14 Phase 4.)*

## Completion notes

_Filled in when done._
