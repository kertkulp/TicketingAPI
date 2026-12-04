# Build Plan: Event Ticketing API

Stack: ASP.NET Core (C#), EF Core, PostgreSQL, React frontend.
Focus: concurrency-safe seat booking, temporary holds, idempotency, webhooks.

## Phase 0: Setup

- [x] Install .NET SDK, Docker, editor, and `dotnet-ef` tool
- [x] Create solution with API project and xUnit test project
- [x] Run the template once, then remove the sample code
- [x] Add `docker-compose.yml` with Postgres
- [x] Create GitHub repo, README stub, and this plan

## Phase 1: Core domain and CRUD

- [x] Model entities: `Event`, `Seat` (per-seat rows), `Booking`
- [x] Set up EF Core with Postgres, `AppDbContext`, and Fluent API configuration
- [x] Unique index on `(EventId, Row, Number)`
- [x] Create and read the first migration
- [x] Endpoints: create (with seat generation), list (paged), details, seat map, update, delete
- [x] Request/response DTOs as records, validation, `ProblemDetails` errors
- [x] Paging, `AsNoTracking()`, projections, no N+1 queries
- [x] OpenAPI document with Scalar UI, and one integration test with `WebApplicationFactory`

## Phase 2: Auth

- [ ] User registration and login with JWT
- [ ] Roles: `Organizer` and `Customer`
- [ ] Protect endpoints: only organizers create events, only customers book

## Phase 3: Booking and concurrency (the core of the project)

- [ ] Implement booking a seat
- [ ] Write a test firing ~50 parallel requests at the last seat and watch it fail
- [ ] Fix with optimistic concurrency (version column) or transaction with row locking
- [ ] Understand the tradeoffs, ideally compare both approaches
- [ ] Add idempotency keys so retries don't create duplicate bookings

## Phase 4: Temporary holds

- [ ] Add a "held" status with an expiry time
- [ ] `BackgroundService` that releases expired holds
- [ ] Handle a hold expiring while the user is paying

## Phase 5: Payments

- [ ] Fake payment provider endpoint that calls back via webhook
- [ ] Verify webhook signatures (HMAC)
- [ ] Handle duplicate and out-of-order callbacks
- [ ] Confirm the booking when payment succeeds

## Phase 6: Testing (dedicated pass)

- [ ] Unit tests for business rules (xUnit)
- [ ] Integration tests with `WebApplicationFactory` and Testcontainers (real Postgres)
- [ ] Keep the Phase 3 concurrency test permanently in the suite

## Phase 7: Real-time and frontend

- [ ] SignalR hub broadcasting seat availability changes
- [ ] React app: event list, seat picker, checkout, organizer view
- [ ] Subscribe to SignalR updates so seats change live

## Phase 8: Production polish

- [ ] Serilog structured logging, health checks, rate limiting
- [ ] Full Docker Compose setup so `docker compose up` runs everything
- [ ] GitHub Actions: build, test, lint on every push
- [ ] k6 load test showing behavior under concurrent booking load

## Phase 9: README

- [ ] Architecture diagram
- [ ] How double booking is prevented, and why that approach
- [ ] Tradeoffs considered
- [ ] Load test results
- [ ] How to run the project

## Notes

- Write the core logic (Phases 3-5) yourself; use Claude for review, boilerplate, and explanations.
- Realistic total: 3-4 weeks part-time. Phases 0-3 alone make a decent portfolio piece.
