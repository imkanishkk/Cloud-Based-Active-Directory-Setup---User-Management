# Cloud-Based Active Directory System

This repository contains an interview-ready mini enterprise identity system built around a cloud directory style architecture.

## What it includes

- ASP.NET Core backend API for authentication, authorization, users, groups, roles, password reset, policy enforcement, and audit logging
- Simple admin dashboard frontend for managing users, groups, roles, and reviewing activity
- Cloud directory abstraction with a mock Microsoft Entra ID style provider
- Security-focused design with MFA flags, password policy checks, account lockout handling, JWT auth, and audit trails

## Architecture

```text
Users -> Web Portal -> Backend API -> Cloud Directory Service
                              |
                              -> Database / Audit Logs
```

## Project structure

- `frontend/` admin dashboard
- `backend/CloudDirectory.Api/` ASP.NET Core Web API

## Key features

- User management: create, update, disable, reset password
- Group management: create groups, assign users, attach permissions
- Role-based access control: admin, manager, auditor, user
- Authentication: login, JWT token issuance, MFA requirement flag
- Authorization: permission checks per endpoint
- Security policies: complexity, minimum length, lockout on repeated failures
- Logging and monitoring: authentication, user lifecycle, permission and membership changes
- Cloud integration: mock Entra-style directory sync service for demo workflows

## Run notes

This environment does not currently have the .NET SDK or Node.js installed, so the code was authored directly but not built locally here.

When you have the required tooling installed:

1. Install .NET 8 SDK
2. From `backend/CloudDirectory.Api`, run `dotnet restore`
3. Run `dotnet run`
4. Open `frontend/index.html` in a browser, or host it with any static server

## Suggested next step

Replace the mock cloud directory provider with real Microsoft Entra ID integration and move the in-memory store to SQL Server or PostgreSQL for production-style persistence.
