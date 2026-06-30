# US-011 — Function calling + multi-step agent

**Phase:** 5
**Status:** ⬜ To do

## Story

**As a** learner,
**I want** the agent to call a second tool via function calling and chain retrieval + tool calls before answering,
**so that** I learn tool registration, the call/return loop, and multi-step reasoning.

## Acceptance criteria

- [ ] A second tool is registered (e.g. `get_document_metadata` or a date/calc function).
- [ ] The agent can chain retrieval + a tool call before producing an answer (rungs 3–4 of the agent ladder, §8).
- [ ] A question requiring both a tool call and document retrieval is answered correctly.

## Tasks

- [ ] Register a function-calling tool with the agent.
- [ ] Enable multi-step reasoning (Semantic Kernel / Microsoft Agent Framework is the upgrade path if needed).
- [ ] Verify a combined tool-call + retrieval question.

## Definition of done

The agent answers a question that requires both a tool call and document retrieval. *(Architecture §8 ladder rungs 3–4, §14 Phase 5.)*

## Completion notes

_Filled in when done._
