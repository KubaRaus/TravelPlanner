# Travel Planner API

Portfolio-ready backend project in C# / .NET 10 built with ASP.NET Core Minimal APIs.

## Tech stack

- .NET 10, ASP.NET Core Minimal APIs
- PostgreSQL + Entity Framework Core
- JWT authentication
- External API integrations:
  - Nominatim (OpenStreetMap geocoding)
  - Open-Meteo (weather forecast)
- xUnit integration tests with `WebApplicationFactory`
- Docker Compose (`api` + `postgres`)

## Architecture

- `src/TravelPlanner.Api` - HTTP endpoints, auth pipeline, request/response contracts
- `src/TravelPlanner.Application` - domain entities + abstractions
- `src/TravelPlanner.Infrastructure` - EF Core, JWT/password services, HTTP clients
- `tests/TravelPlanner.IntegrationTests` - integration tests (auth, trips, external endpoints)

## Quick start (Docker)

```bash
docker compose up --build
```

API runs on `http://localhost:8080`.

## Quick start (local)

1. Start PostgreSQL (e.g., with Docker):
   ```bash
   docker run --name travelplanner-pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=travelplanner -p 5432:5432 -d postgres:17
   ```
2. Run API:
   ```bash
   dotnet run --project src/TravelPlanner.Api
   ```

The app applies migrations on startup (`RunMigrationsOnStartup=true` by default).

## Main endpoints

### Auth

- `POST /auth/register`
- `POST /auth/login`

### Trips (JWT required)

- `POST /trips`
- `GET /trips`
- `GET /trips/{id}`
- `POST /trips/{id}/places`

### External data (JWT required)

- `GET /places/geocode?query=Krakow`
- `GET /weather?lat=50.06143&lon=19.93658&date=2026-06-11`

## Sample flow (curl)

Register:

```bash
curl -X POST http://localhost:8080/auth/register \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"demo@example.com\",\"password\":\"Password123!\"}"
```

Login:

```bash
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"demo@example.com\",\"password\":\"Password123!\"}"
```

Use returned JWT:

```bash
curl -X POST http://localhost:8080/trips \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"City break\",\"startDate\":\"2026-06-10\",\"endDate\":\"2026-06-15\"}"
```

## Run tests

```bash
dotnet test
```

