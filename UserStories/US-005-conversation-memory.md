# US-005 — Conversation memory

**Phase:** 2
**Status:** ⬜ To do

## Story

**As a** user,
**I want** the assistant to remember earlier turns in a conversation,
**so that** I can ask follow-up questions without repeating context.

## Acceptance criteria

- [ ] The Foundry conversation/thread id is persisted per conversation (`conversations.foundry_conversation_id`).
- [ ] Multi-turn context is maintained across messages.
- [ ] Long histories are summarized so context stays within the model window.

## Tasks

- [ ] Persist and reuse the Foundry conversation id (rung 2 of the agent ladder, §8).
- [ ] Add history summarization when the conversation grows large.
- [ ] Verify follow-up questions resolve using prior context.

## Definition of done

A follow-up question uses prior turns correctly, and long chats stay within the context window. *(Architecture §8 ladder rung 2, §14 Phase 2.)*

## Completion notes

_Filled in when done._
