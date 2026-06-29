# Mrkt — Property Marketplace API

A backend for a property marketplace platform (Hovmart assessment), covering **Sign Up**, **KYC Verification**, and **Payment Processing**.

## Architecture

Clean Architecture with 5 projects:

```
src/
├── Mrkt.API/           → Controllers, Program.cs (Presentation)
├── Mrkt.Application/   → CQRS Actions (Commands/Queries), Service Interfaces
├── Mrkt.Infrastructure/→ EF Core, JWT, BCrypt, Service Implementations
├── Mrkt.Domain/        → Entities, Enums
└── Mrkt.Contracts/     → Shared DTOs, BaseResponse
```

**Stack:** ASP.NET Core 9 · SQL Server · EF Core 9 · MediatR · FluentValidation · FluentResults · BCrypt · JWT Bearer

## Quick Start

1. Update `appsettings.json` connection string if needed (defaults to `Server=.;Database=MrktDb`)
2. Run:
```bash
dotnet run --project src/Mrkt.API
```
3. Open Swagger: `https://localhost:7049/swagger`

> Database is auto-created and migrated on first run. Admin account seeded: `admin@mrkt.com` / `Admin@1234`

## API Endpoints

### Auth (`/api/auth`)
| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/register` | None | Register as Buyer or Agent |
| POST | `/login` | None | Login, receive JWT + refresh token |
| POST | `/refresh-token` | None | Renew access token |
| POST | `/forgot-password` | None | Request password reset |
| POST | `/reset-password` | None | Apply new password |
| GET | `/me` | JWT | Current user info |

### KYC (`/api/kyc`)
| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/submit` | JWT (any) | Submit document for verification |
| GET | `/status` | JWT (any) | Check own KYC status |
| GET | `/pending` | JWT (Admin) | List all pending KYC records |
| GET | `/{id}` | JWT (Admin) | Get specific KYC record |
| POST | `/{id}/approve` | JWT (Admin) | Approve a KYC submission |
| POST | `/{id}/reject` | JWT (Admin) | Reject with a reason |

### Payments (`/api/payments`)
| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/initiate` | JWT (any) | Start payment, get reference + URL |
| POST | `/verify` | JWT (any) | Verify payment by reference |
| GET | `/history` | JWT (any) | Own payment history |
| GET | `/{id}` | JWT (any) | Payment detail |

## Key Design Decisions

**CQRS via MediatR** — Each operation is a self-contained Command or Query record with its own validator and handler. Isolated, testable, single-responsibility.

**FluentResults** — All service methods return `Result<T>` instead of throwing exceptions. The `BaseController.HandleResult()` maps failures to appropriate HTTP status codes (404/409/400).

**JWT + Role-based Auth** — Stateless access tokens with a 60-minute expiry and 30-day refresh tokens. Admin routes use `[Authorize(Roles = "Admin")]`.

**Payment Flow (mock)** — `initiate` creates a `Pending` record with a mock redirect URL. `verify` marks it `Successful`. In production, swap in the Paystack or Flutterwave SDK.

**KYC Flow** — Users submit document URL + type → status `Pending`. Admins approve or reject. Users can only have one active pending submission.

## Loom Video Guide

1. Show solution structure (5 projects, Clean Architecture)
2. Live demo: Register → Login → get JWT
3. Live demo: Submit KYC → check status → Admin approve
4. Live demo: Initiate payment → verify → view history
5. Explain design decisions (CQRS, FluentResults, JWT)
