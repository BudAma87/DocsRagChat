# US-008 — IaC (Bicep) + CI/CD (GitHub Actions OIDC)

**Phase:** 3
**Status:** ⬜ To do

## Story

**As a** developer,
**I want** the Azure resources defined in Bicep and a GitHub Actions pipeline that builds, tests, and deploys via OIDC,
**so that** a push deploys the app repeatably with no stored secrets.

## Acceptance criteria

- [ ] `infra/main.bicep` provisions the resource group: App Service, Static Web Apps, PostgreSQL, Storage, Key Vault, App Insights.
- [ ] `.github/workflows/ci.yml` builds API + frontend, runs tests, and deploys via OIDC federation.
- [ ] The eval job runs as a non-blocking CI step (see US-009).
- [ ] Optionally switch Foundry from basic to standard setup so docs stay in-tenant.

## Tasks

- [ ] Author `main.bicep` for all resources.
- [ ] Configure OIDC federation between GitHub and Azure.
- [ ] Write the build/test/deploy workflow + non-blocking eval job.

## Definition of done

A push deploys the app to Azure via OIDC with no stored secrets. *(Architecture §12, §14 Phase 3.)*

## Completion notes

_Filled in when done._
