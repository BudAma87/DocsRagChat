# US-012 — Prompt-injection defense + injection eval cases

**Phase:** 5
**Status:** ⬜ To do

## Story

**As a** developer treating uploaded documents as untrusted input,
**I want** prompt-injection defenses in place and injection attempts tracked in the eval set,
**so that** a malicious document can't hijack the agent, and a regression shows up as a failing metric.

## Acceptance criteria

- [ ] Retrieved chunks are wrapped as clearly delimited "context" the model is told to treat as reference only; the system instruction stays authoritative.
- [ ] The agent answers only from retrieved documents and refuses otherwise (hallucination + injection guard).
- [ ] Foundry/Azure OpenAI content filtering is enabled; model output never triggers side effects.
- [ ] Injection cases in `eval/dataset.jsonl` confirm the agent ignores them (refusal correctness).

## Tasks

- [ ] Harden the system prompt + context delimiting.
- [ ] Enable content filtering; audit that no tool causes side effects from model text alone.
- [ ] Add injection cases to the eval set and confirm they pass.

## Definition of done

The agent passes the injection checks in the eval set. *(Architecture §8 prompt-injection defense, §14 Phase 5.)*

## Completion notes

_Filled in when done._
