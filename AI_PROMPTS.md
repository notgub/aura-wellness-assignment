# AI Prompts & Iteration Log

This document records the interaction process with the AI agent ("Antigravity") to build the Clinic POS MVP.

## Process Overview

The development followed a phased approach:

1.  **Core Slice**: Setup, Basic CRUD, Frontend integration.
2.  **Section B**: Authorization, User Management, Tenant Isolation.
3.  **Finalizing**: Dockerization, Testing, Restructuring.
4.  **Refinement**: Fixing Frontend Authentication & UI.
5.  **Section C**: Appointment Scheduling (Backend).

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

### Phase 6: Frontend Auth & UI

- **Issue**: "Failed to load patients".
- **Fix**: Implemented Login Page, updated API client interceptor.
- **Refinement**: User requested UI improvements (Logout, Dropdown for Tenant).
  - Implemented `TenantSelector.tsx` changes and `login/page.tsx` dropdown.

### Phase 7: Appointment Scheduling (Section C)

- **Prompt**: "Implement Create Appointment (C1), Prevent Duplicates (C2), RabbitMQ (C3)".
- **Implementation**:
  - **Models**: Updated `Appointment` with `BranchId`, `StartAt`.
  - **Database**: Added Unique Index `{TenantId, PatientId, BranchId, StartAt}`.
  - **RabbitMQ**: Added `RabbitMqService`.
    - _Challenge_: `RabbitMQ.Client` v7 breaking changes (`IModel` missing).
    - _Fix_: Downgraded to v6.8.1.
    - _Challenge_: `BrokerUnreachableException` on startup.
    - _Fix_: Corrected hostname to `rabbitmq` (was `rabbit`) and ensured DI service registration.
    - _Bug_: Accidentally removed `IJwtTokenGenerator` while fixing Program.cs.
    - _Fix_: Restored `IJwtTokenGenerator`.
- **Verification**: `verify_appointments.sh` now passes (201 for OK, 409 for Duplicate).

## Validation & Quality Check

- **Correctness**: Every major feature was verified with a manual script or `curl` commands.
- **Tests**: Integration tests cover the critical path (Tenant Isolation, Duplicate Check).
- **Refactoring**: When tests failed, we didn't just suppress them; we fixed the root cause (e.g., config injection, header propagation, dependency versioning).
