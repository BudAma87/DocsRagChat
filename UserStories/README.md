# FoundryDocsChat — User Stories

Step-by-step backlog derived from [`FoundryDocsChat-Architecture.md`](../FoundryDocsChat-Architecture.md) (§14 build plan) and [`README.md`](../README.md).

**How this works:** stories are built one at a time. Each story file holds its acceptance criteria and a task checklist. When a story is finished, its status here flips to ✅ **Done** and the story file's **Completion notes** section is filled in.

## Status legend

| Symbol | Meaning |
|---|---|
| ✅ | Done |
| 🚧 | In progress |
| ⬜ | To do |

## Backlog

| # | Story | Phase | Status |
|---|---|---|---|
| [US-001](./US-001-project-setup.md) | Project setup & solution scaffold | Setup | ✅ Done |
| [US-002](./US-002-foundry-rag-slice.md) | Prove the Foundry RAG path (upload + ask over HTTP) | 1 | ⬜ To do |
| [US-003](./US-003-persistence.md) | Persistence — PostgreSQL + EF Core | 2 | ⬜ To do |
| [US-004](./US-004-chat-ui-streaming.md) | Next.js chat UI + SSE streaming + sources panel | 2 | ⬜ To do |
| [US-005](./US-005-conversation-memory.md) | Conversation memory | 2 | ⬜ To do |
| [US-006](./US-006-auth-secrets.md) | Entra ID auth + Key Vault + Managed Identity | 3 | ⬜ To do |
| [US-007](./US-007-observability.md) | OpenTelemetry GenAI traces → App Insights | 3 | ⬜ To do |
| [US-008](./US-008-iac-cicd.md) | IaC (Bicep) + CI/CD (GitHub Actions OIDC) | 3 | ⬜ To do |
| [US-009](./US-009-eval-harness.md) | RAG eval harness (dataset + runner + eval_runs) | 4 | ⬜ To do |
| [US-010](./US-010-self-built-rag.md) | SelfBuiltRagService + managed-vs-self-built comparison | 4 | ⬜ To do |
| [US-011](./US-011-agent-depth.md) | Function calling + multi-step agent | 5 | ⬜ To do |
| [US-012](./US-012-prompt-injection.md) | Prompt-injection defense + injection eval cases | 5 | ⬜ To do |

## Notes

- Each phase ships and is learned before the next begins. The `IRagService` seam and the eval set carry through every phase.
- Story granularity follows the build plan: setup first, then one or more stories per phase.
