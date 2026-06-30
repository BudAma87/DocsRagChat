# US-006 — Entra ID auth + Key Vault + Managed Identity

**Phase:** 3
**Status:** ⬜ To do

## Story

**As a** developer productionizing the app,
**I want** Microsoft Entra ID sign-in, secrets in Key Vault, and Managed Identity for service-to-Azure auth,
**so that** the app uses real Azure identity with no keys in code, and users only see their own data.

## Acceptance criteria

- [ ] The Next.js app signs the user in; the API validates the JWT.
- [ ] Every document and conversation is scoped to `user_id` (authorization enforced).
- [ ] `DefaultAzureCredential` is used (az login locally, Managed Identity in cloud) — no API keys.
- [ ] Secrets (project endpoint, DB connection, Blob connection) resolve from Key Vault.

## Tasks

- [ ] Add Entra ID app registration + auth middleware on the API; sign-in on the frontend.
- [ ] Enforce per-user authorization on documents and conversations.
- [ ] Move secrets to Key Vault; reference via Managed Identity.

## Definition of done

A signed-in user sees only their own data; the app reads secrets from Key Vault via Managed Identity. *(Architecture §11, §14 Phase 3.)*

## Completion notes

_Filled in when done._
