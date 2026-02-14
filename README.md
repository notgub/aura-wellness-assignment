# Aura Wellness Clinic POS

A comprehensive Point of Sale (POS) system for "Aura Wellness" clinic, featuring multi-tenancy, role-based access control, and appointment scheduling.

## Architecture & Tenant Safety

The system uses a **Single Database, Shared Schema** approach for multi-tenancy, ensuring data isolation through **Global Query Filters** in Entity Framework Core.

- **Tenant Identification**:
  - Authenticated requests: `TenantId` is extracted from the JWT token claims.
  - Public/Login requests: `TenantId` is read from the `X-Tenant-Id` header.
- **Data Isolation**:
  - All tenant-specific entities (`Patient`, `User`, `Branch`, `Appointment`) implement `IMustHaveTenant`.
  - EF Core automatically filters queries to include `WHERE "TenantId" = @CurrentTenantId`.
  - This prevents accidental data leakage between tenants at the database query level.
- **Messaging & Event-Driven**:
  - Uses **RabbitMQ** to publish domain events (e.g., `AppointmentCreated`).
  - Enables loose coupling for future services (e.g., Notifications, Billing).
- **Caching**:
  - Uses **Redis** (StackExchange.Redis) to cache frequently accessed data (e.g., Patient Lists).
  - Implements tenant-aware cache keys (`tenant:{id}:...`) and automatic invalidation on updates.
- **Auditing**:
  - All entities implement `IAuditableEntity` (`CreatedAt`, `CreatedBy`).
  - Automatically populated by `ClinicDbContext` based on the authenticated user.

## Assumptions & Tradeoffs

- **Security**:
  - JWT tokens are signed with a symmetric key for simplicity in this MVP. Production should use asymmetric keys or an identity provider.
  - CORS is open to localhost:3000.
- **Database**:
  - Uses PostgreSQL with a single schema. We assume tenants are medium-sized and don't require separate databases (which would be costlier but more isolated).
- **Validation**:
  - Basic validation is implemented. Complex business rules (e.g. complex appointment overlaps) are kept simple for MVP.
- **Frontend**:
  - Built with Next.js (App Router) and Tailwind CSS.
  - "Appointment Scheduling" UI is not fully implemented in this version (Backend support only).

## Prerequisites

- Docker & Docker Compose
- .NET 10 SDK (Nightly) - _Managed by Docker_
- Node.js 18+ (for local dev only)

## How to Run

1. Run the entire stack (Backend, Frontend, DB, Redis, RabbitMQ) with a single command:

```bash
docker compose up --build -d
```

- **Frontend App**: http://localhost:3000
  - **Login**: http://localhost:3000/login (Default: `admin@tenant-a.com` / `password` / `tenant-a`)
- **Backend API**: http://localhost:5152
- **Swagger UI**: http://localhost:5152/swagger

2. **Verify Implementation**:
   Scripts are provided to verify specific features without needing the UI.

```bash
# Verify Appointment Scheduling (Duplicates, Events)
./verify_appointments.sh

# Verify Caching (Redis Hits/Misses)
./verify_caching.sh

# Verify Auditing (CreatedAt/By fields)
./verify_auditing.sh
```

## Seeded Users

The system seeds default users for testing. Password for all is `password`.

| Tenant   | Role   | Username              | Password   | Permissions            |
| -------- | ------ | --------------------- | ---------- | ---------------------- |
| Tenant A | Admin  | `admin@tenant-a.com`  | `password` | Full Access            |
| Tenant A | User   | `user@tenant-a.com`   | `password` | Create/View Patients   |
| Tenant A | Viewer | `viewer@tenant-a.com` | `password` | View Patients Only     |
| Tenant B | Admin  | `admin@tenant-b.com`  | `password` | Full Access (Isolated) |

## API Examples

### 1. Login (Get Token)

```bash
TOKEN=$(curl -s -X POST http://localhost:5152/api/auth/login \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant-a" \
  -d '{"username": "admin@tenant-a.com", "password": "password"}' | jq -r .token)
echo $TOKEN
```

### 2. Create Patient

```bash
curl -i -X POST http://localhost:5152/api/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"firstName": "John", "lastName": "Doe", "phoneNumber": "555-0123"}'
```

### 3. List Patients

```bash
curl -i -X GET http://localhost:5152/api/patients \
  -H "Authorization: Bearer $TOKEN"
```

### 4. Create Appointment

```bash
curl -i -X POST http://localhost:5152/api/appointments \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "patientId": 1,
    "branchId": 1,
    "startAt": "2026-03-01T09:00:00Z"
  }'
```

## Running Tests

Integration tests are located in `src/backend/ClinicPos.Tests`.

To run them using Docker (if configured) or locally with .NET SDK:

```bash
cd src/backend
dotnet test
```

_Note: Tests use an InMemory database for speed and isolation._
