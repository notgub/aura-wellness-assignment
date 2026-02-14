# AI Prompts & Iteration Log

This document records the interaction process with the AI agent ("Antigravity") to build the Clinic POS MVP.

## Process Overview

The development followed a phased approach:

1.  **Core Slice**: Setup, Basic CRUD, Frontend integration.
2.  **Section B**: Authorization, User Management, Tenant Isolation.
3.  **Section C (Partial)**: Appointment Scheduling Model (Cancelled).
4.  **Finalizing**: Dockerization, Testing, Restructuring.
5.  **Refinement**: Fixing Frontend Authentication.

## Prompt Log

### Phase 1: Initial Setup

- **Prompt**: "Create a new .NET 8 Web API solution... Setup EF Core with PostgreSQL... Create a Next.js frontend..."
- **Iteration**: The AI initially proposed a standard clean architecture. We refined this to be simpler for an MVP (Vertical Slice-ish features) but kept Core/Infrastructure separation.
- **Validation**: Verified the solution structure and basic build.

### Phase 2: Tenant Isolation

- **Prompt**: "Implement tenant isolation using a header `X-Tenant-Id`..."
- **Iteration**: The AI suggested using Global Query Filters in EF Core.
- **Challenge**: ensuring the Tenant ID is available in the DbContext.
- **Solution**: Implemented `ITenantService` and `HeaderTenantService` to inject the ID from the HTTP Context.

### Phase 3: Authorization (Section B)

- **Prompt**: "Add JWT authentication and Role-based access (Admin, User, Viewer)..."
- **Iteration**:
  - The AI added `JwtTokenGenerator` and `AuthController`.
  - We encountered an issue where `X-Tenant-Id` header was needed for login, but subsequent requests should use the Token's claim.
  - **Refinement**: Updated `HeaderTenantService` to prioritize the generic `tenantId` claim from the Principal if authenticated, falling back to header only for public endpoints.
- **Validation**: Used `curl` to verify Admin can create, Viewer cannot.

### Phase 4: Docker & Testing

- **Prompt**: "Dockerize the app and add integration tests..."
- **Iteration 1**: Created Dockerfiles. `docker-compose` failed due to missing Context. Fixed paths.
- **Iteration 2**: Tests failed due to missing Configuration (connection strings, jwt secrets).
  - **Fix**: Injected `IConfiguration` values directly in `CustomWebApplicationFactory`.
- **Iteration 3**: Docker build failed due to `.dockerignore` excluding solution files.
  - **Fix**: Adjusted `.dockerignore` and Dockerfile `COPY` instructions.
- **Iteration 4**: Runtime version mismatch in Docker (Nightly build).
  - **Fix**: Added `ENV DOTNET_ROLL_FORWARD=LatestMajor`.
- **Validation**: Created `verify_docker.sh` to run manual `curl` commands against the live container stack.

### Phase 5: Restructuring

- **Prompt**: "Restructure to /src/backend and /src/frontend..."
- **Action**: Moved files and updated `docker-compose.yml` contexts.

### Phase 6: Frontend Auth Fix

- **Issue**: "Failed to load patients".
- **Investigation**: API returned 401 Unauthorized because Frontend wasn't sending a token.
- **Fix**:
  1.  Updated `api.ts` to attach `Authorization` header from localStorage.
  2.  Created `src/frontend/client/app/login/page.tsx` (App Router).
  3.  Resolved conflict between `src/pages` (Pages Router) and `app` (App Router) by removing `src`.
  4.  Rebuilt client container.

## Validation & Quality Check

- **Correctness**: Every major feature was verified with a manual script or `curl` commands.
- **Tests**: Integration tests cover the critical path (Tenant Isolation, Duplicate Check).
- **Refactoring**: When tests failed, we didn't just suppress them; we fixed the root cause (e.g., config injection, header propagation).
