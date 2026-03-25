# Travel Planner (Fullstack)

Portfolio-ready fullstack project with .NET backend and React frontend.

## Tech stack

### Backend

- .NET 10, ASP.NET Core Minimal APIs
- PostgreSQL + Entity Framework Core
- JWT authentication
- External API integrations:
  - Nominatim (OpenStreetMap geocoding)
  - Open-Meteo (weather forecast)
- xUnit integration tests with `WebApplicationFactory`

### Frontend

- React + TypeScript + Vite
- React Router
- JWT token flow (login/register/logout + protected routes)
- Vitest + Testing Library

## Architecture

- `src/TravelPlanner.Api` - HTTP endpoints, auth pipeline, request/response contracts
- `src/TravelPlanner.Application` - domain entities + abstractions
- `src/TravelPlanner.Infrastructure` - EF Core, JWT/password services, HTTP clients
- `tests/TravelPlanner.IntegrationTests` - backend integration tests
- `frontend` - React UI (auth, trips, trip details, place/weather view)

## Runbook (recommended)

### 1) Start backend + database (Docker)

```bash
docker compose up --build
```

Backend API: `http://localhost:8080`

### 2) Start frontend (local dev)

```bash
cd frontend
npm install
npm run dev
```

Frontend app: `http://localhost:5173`

The frontend uses `VITE_API_BASE_URL` and defaults to `http://localhost:8080`.

## Endpoints

- `GET /` - API info
- `GET /health` - health check
- `POST /auth/register`
- `POST /auth/login`
- `POST /trips` (JWT)
- `GET /trips` (JWT)
- `GET /trips/{id}` (JWT)
- `POST /trips/{id}/places` (JWT)
- `GET /places/geocode?query=...` (JWT)
- `GET /weather?lat=...&lon=...&date=...` (JWT)

## Demo flow (interview-ready)

1. Register a user in UI (`/register`).
2. Login and open Trips dashboard.
3. Create a trip with date range.
4. Open trip details and add a place using search query.
5. Click **Load weather** for a place and discuss weather code / min / max.
6. Show API health endpoint (`/health`) and mention integration tests.

## Local testing

### Backend tests

```bash
dotnet test TravelPlanner.slnx -c Release
```

### Frontend tests

```bash
cd frontend
npm run test:run
```

### Frontend production build

```bash
cd frontend
npm run build
```

## CV highlights

- Built a production-style .NET API with layered architecture, JWT auth, PostgreSQL, and external API integrations.
- Implemented end-to-end fullstack feature flow in React/TypeScript: auth, trip CRUD flow, geocoding, weather visualization.
- Added automated backend integration tests and frontend component/routing tests.
- Containerized backend stack with Docker Compose and documented full runbook for local development/demo.

