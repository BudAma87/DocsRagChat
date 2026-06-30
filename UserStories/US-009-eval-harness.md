# US-009 — RAG eval harness (dataset + runner + eval_runs)

**Phase:** 4
**Status:** ⬜ To do

## Story

**As a** learner,
**I want** a version-controlled eval set and a runner that scores RAG quality against `IRagService`,
**so that** every change to chunking, top-k, the prompt, or the model becomes a number I can move — and I can baseline `FoundryRagService`.

## Acceptance criteria

- [ ] `eval/dataset.jsonl` holds ~20–40 Q/expected pairs, including refusal cases and a couple of injection attempts.
- [ ] The runner drives `IRagService` directly (no HTTP) and scores: groundedness, answer relevance, retrieval quality, citation accuracy, refusal correctness (Azure AI Evaluation SDK).
- [ ] Each run writes a summary to the `eval_runs` table and prints a table.
- [ ] `FoundryRagService` has a baseline score recorded.

## Tasks

- [ ] Build `eval/dataset.jsonl` over a fixed sample corpus.
- [ ] Implement the runner in `eval/FoundryDocsChat.Eval` against `IRagService`.
- [ ] Persist results to `eval_runs`; print a summary table.
- [ ] Wire into CI as a non-blocking job first.

## Definition of done

You can run the eval set against `FoundryRagService` and see scored metrics persisted to `eval_runs`. *(Architecture §9, §14 Phase 4.)*

## Completion notes

_Filled in when done._
