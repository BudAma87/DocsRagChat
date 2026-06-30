# US-007 — OpenTelemetry GenAI traces → App Insights

**Phase:** 3
**Status:** ⬜ To do

## Story

**As a** developer,
**I want** AI-specific telemetry — span trees for each ask, with tool calls, retrieval latency, and token counts — exported to Application Insights,
**so that** I can see why an answer was slow, expensive, or wrong, and chart cost per user/conversation.

## Acceptance criteria

- [ ] Each ask is instrumented as an OTel span tree (agent run → `file_search` tool call → model call).
- [ ] Input/output token counts recorded as span attributes.
- [ ] Retrieved-chunk ids and citation counts logged per answer.
- [ ] Traces export to Application Insights; a workbook shows latency, token cost, and error rate.

## Tasks

- [ ] Wire OpenTelemetry GenAI semantic-convention spans from the Foundry/OpenAI SDKs.
- [ ] Export to App Insights; add cost + quality span attributes.
- [ ] Build the App Insights workbook + a per-user daily token budget alert.

## Definition of done

You can see per-request token cost and an agent-run span tree in App Insights. *(Architecture §10, §14 Phase 3.)*

## Completion notes

_Filled in when done._
