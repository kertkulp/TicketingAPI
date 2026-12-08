# Ticketing API

Event ticketing backend built with ASP.NET Core, EF Core, and PostgreSQL.
Focus: concurrency-safe seat booking, temporary holds, idempotent requests, and webhooks.

**Status:** in progress

## Current features

- Create events with generated seat maps
- List events (paged, filterable by name and date)
- Event details and seat map
- Update and delete events (delete blocked if bookings exist)

## Prerequisites

- .NET 10 SDK
- Docker
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef --version "10.*"`

## How to run

```bash
docker compose up -d
dotnet ef database update --project src/Ticketing.Api
dotnet run --project src/Ticketing.Api
```

## URLs

- API: http://localhost:5040
- Scalar (API docs): http://localhost:5040/scalar/v1

## Running tests

Postgres must be running (`docker compose up -d`), then:

`dotnet test`
