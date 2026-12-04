# GwEquivalent API

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Minimal_APIs-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-EF_Core_10-4169E1?logo=postgresql&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Vertical_Slice-orange)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)
![Render](https://img.shields.io/badge/Deployed_on-Render-46E3B7?logo=render&logoColor=white)

REST API of the **Warhammer Proxy Tactical** project: a catalogue of Warhammer universes, armies and miniatures, each miniature being linked to **3D-printable STL equivalents** ("proxies") with a preview picture.
Built with **ASP.NET Core Minimal APIs** and organised in **Vertical Slices**.

🔗 **Live API (Render):** <https://gwequivalent-api-host.onrender.com/swagger>

---

## Table of contents

- [Goal of the project](#goal-of-the-project)
- [Features](#features)
- [Tech stack](#tech-stack)
- [Architecture: Vertical Slice](#architecture-vertical-slice)
- [Project structure](#project-structure)
- [Data model](#data-model)
- [API reference](#api-reference)
- [Configuration](#configuration)
- [Getting started](#getting-started)
- [Database and migrations](#database-and-migrations)
- [Docker](#docker)
- [Deployment (Render + Supabase)](#deployment-render--supabase)
- [Authentication](#authentication)
- [Roadmap](#roadmap)
- [Author](#author)
- [License](#license)

---

## Goal of the project

Miniature wargamers who 3D-print their armies need to find **equivalent models** to the official ones.
This API is the backend that:

1. Organises the catalogue: **Universe → Army → Miniature → STL**.
2. Stores a **preview image** and a **link to the STL file** for each equivalent.
3. Serves a random **lore quote** per universe for the UI.
4. Protects everything behind **JWT authentication**.

It is also a learning project: clean Vertical Slice architecture, validation pipeline, file upload to object storage, JWT security, containerised deployment.

---

## Features

- **Catalogue management** — full CRUD on armies, miniatures and STLs (create, list, get, update, delete).
- **Search** — filter armies and miniatures by name (`?search=`).
- **Image upload** — multipart upload (JPG / PNG / WebP, 5 MB max) stored in **Supabase Storage**; the public URL is saved in the database. Images are removed from storage when their entity is deleted.
- **Users and login** — accounts with hashed passwords and avatar; login returns a **JWT** valid 6 hours.
- **Request validation** — every request is validated with FluentValidation before reaching the handler; errors come back in a uniform JSON format.
- **Quotes** — random quote for a given universe.
- **Swagger UI** — interactive documentation at `/swagger`.
- **Docker image** ready for deployment.

---

## Tech stack

| Area | Technology |
|---|---|
| Runtime / framework | **.NET 10**, **ASP.NET Core Minimal APIs** |
| Database | **PostgreSQL** via **EF Core 10** + Npgsql |
| Validation | **FluentValidation** |
| Authentication | **JWT Bearer** (HMAC-SHA512), ASP.NET Core Identity `PasswordHasher` |
| File storage | **Supabase Storage** (C# client) |
| API docs | **Swashbuckle** (Swagger UI) |
| Tests | **xUnit** (project scaffolded) |
| Packaging / hosting | **Docker**, **Render** |

---

## Architecture: Vertical Slice

Instead of organising code by technical layer (controllers / services / repositories), the Application project is organised **by feature**. Each use case is a **slice**: one file that contains everything needed to handle one request, from route to database.

```
Application/
└── Armies/
    ├── _Group.cs     → route group: prefix, Swagger tag, authorization
    ├── Create.cs     → Request + Validator + Handler (POST)
    ├── Get.cs        → Request + Result + Validator + Handler (GET list)
    ├── GetById.cs
    ├── Update.cs
    └── Delete.cs
```

A slice file such as `Armies/Create.cs` contains:

| Piece | Role |
|---|---|
| `Request` / `Result` | Input and output contract of this use case only |
| `Validator` | FluentValidation rules for this request |
| `Handler` | Implements `IEndpoint`: declares the route (`MapPost`, summary, produced types) **and** the handling logic |

### How slices are wired

```mermaid
flowchart LR
    C([HTTP request]) --> AUTH[JWT authentication<br/>and authorization]
    AUTH --> VF[Validation filter<br/>FluentValidation]
    VF -->|valid| H[Handler of the slice<br/>e.g. Armies/Create]
    VF -->|invalid| E[/400 + error list/]
    H --> DC[IDataContext<br/>EF Core]
    H --> IS[IImageStorageService]
    DC --> PG[(PostgreSQL)]
    IS --> SB[(Supabase Storage)]
```

1. **Auto-registration** — at startup, `RegisterEndpointsFromAssemblyContaining<T>()` scans the Application assembly and registers every class implementing `IEndpoint`.
2. **Auto-mapping** — `MapEndpoints()` calls `MapEndpoint()` on each handler to create its route.
3. **Automatic validation** — for each handler implementing `IEndpoint<TRequest>`, a generic endpoint filter looks up `IValidator<TRequest>` and returns a `400` before the handler runs when the request is invalid.

**Adding a feature = adding files in a feature folder.** No central controller, service interface or registration to edit.

### Solution layout

The solution keeps four projects with clear dependency directions, while the Application project is sliced by feature:

```mermaid
flowchart TD
    Host[Api.Host<br/>composition root, Swagger, auth setup] --> App[Application<br/>feature slices]
    Host --> Infra
    App --> Domain[Domain<br/>entities, enums, IDataContext]
    App --> Infra[Infrastructure<br/>EF Core, migrations, Supabase]
    Infra --> Domain
```

Handlers talk to the database through `IDataContext` (an abstraction of the EF Core context defined in Domain), so slices stay independent from each other and easy to test.

---

## Project structure

```
GwEquivalent.Api.Host/
├── GwEquivalent.Api.Host/              # Composition root
│   ├── Program.cs                      # Pipeline: CORS, auth, Swagger, endpoint mapping
│   ├── Startup.cs                      # Services: EF Core, JWT, Swagger, Supabase, endpoint scan
│   ├── Filters/                        # Swagger schema filter (JSON Patch)
│   └── appsettings.json                # Non-secret defaults
├── GwEquivalent.Application/           # Vertical slices
│   ├── Armies/ · Miniatures/ · Stls/   # Create / Get / GetById / Update / Delete + _Group
│   ├── Universes/ · Quotes/            # Read-only slices
│   ├── Users/                          # Create / Get / Update / Login
│   └── Commons/                        # IEndpoint, ValidationFilter, file helpers
├── GwEquivalent.Domain/                # Entities, enums, IDataContext
├── GwEquivalent.Infrastructure/        # EF Core context, configurations, migrations,
│                                       # DbInitializer (seed), Supabase image service
├── GwEquivalent.Application.Tests/     # xUnit test project
├── Dockerfile
└── GwEquivalent.Api.Host.slnx
```

---

## Data model

```mermaid
erDiagram
    UNIVERSE ||--o{ ARMY : contains
    UNIVERSE ||--o{ QUOTE : has
    ARMY ||--o{ MINIATURE : has
    MINIATURE ||--o{ STL : "has equivalents"

    UNIVERSE {
        guid Id PK
        string Name
        string Tag
        string Description
    }
    ARMY {
        guid Id PK
        string Name
        string Description
        EFaction Faction
        guid UniverseId FK
    }
    MINIATURE {
        guid Id PK
        string Name
        string Image
        string Description
        guid ArmyId FK
    }
    STL {
        guid Id PK
        string Name
        string ImagePath
        string StlUrl
        string Description
        guid MiniatureId FK
    }
    QUOTE {
        guid Id PK
        string Text
        string Author
        guid UniverseId FK
    }
    USER {
        guid Id PK
        string FirstName
        string LastName
        string Username
        string PasswordHash
        string Avatar
    }
```

`EFaction`: Imperium, Chaos, Xenos, Ordre, Mort, Destruction, Loyalistes, Traîtres.
An STL stores a **preview image** (uploaded) and a **link** to the STL file (`StlUrl`); the file itself is not hosted by the API.

---

## API reference

Base URL: `https://localhost:7292` locally. 🔒 = requires `Authorization: Bearer <token>`.
Full interactive documentation: **`/swagger`**.

| Resource | Method and route | Auth | Notes |
|---|---|---|---|
| **Users** | `POST /api/User/login` | — | Body `{ "userName", "password" }` → `{ userId, userName, token, avatar }` |
| | `GET /api/User/` | 🔒 | List users |
| | `POST /api/User/` | 🔒 | `multipart/form-data`: `FirstName`, `LastName`, `Username`, `Password` (8–100 chars), `Avatar` (image) |
| | `PUT /api/User/{UserId}` | 🔒 | `multipart/form-data` |
| **Universes** | `GET /api/Universes/` | 🔒 | List universes |
| **Armies** | `GET /api/Armies/?search=` | 🔒 | Sorted by faction then name, includes universe and miniature count |
| | `GET /api/Armies/{ArmyId}` | 🔒 | |
| | `POST /api/Armies/` | 🔒 | Form: `Name`, `Description`, `Faction`, `UniverseID` |
| | `PUT /api/Armies/{armyId}` | 🔒 | JSON body |
| | `DELETE /api/Armies/{armyId}` | 🔒 | |
| **Miniatures** | `GET /api/Miniatures/{ArmyId}?search=` | 🔒 | Miniatures of an army |
| | `GET /api/Miniatures/GetById/{MiniatureId}` | 🔒 | |
| | `POST /api/Miniatures/` | 🔒 | `multipart/form-data`: `Name`, `Description`, `Image`, `ArmyId` |
| | `PUT /api/Miniatures/{MiniatureId}` | 🔒 | `multipart/form-data` |
| | `DELETE /api/Miniatures/{miniatureId}` | 🔒 | |
| **STLs** | `GET /api/Stls/{MiniatureId}` | 🔒 | STLs of a miniature |
| | `POST /api/Stls/` | 🔒 | `multipart/form-data`: `Name`, `ImagePath` (image), `StlUrl`, `Description`, `MiniatureId` |
| | `PUT /api/Stls/{StlId}` | 🔒 | `multipart/form-data` |
| | `DELETE /api/Stls/{StlId}` | 🔒 | Also deletes the linked image |
| **Quotes** | `GET /api/Quotes/{UniverseId}` | 🔒 | One random quote of the universe |

**Validation errors** (`400`):

```json
{
  "statusCode": 400,
  "type": "Validation",
  "errors": [
    { "propertyName": "Name", "errorMessage": "'Name' must not be empty." }
  ]
}
```

**Example**

```bash
# 1. Log in
curl -X POST https://localhost:7292/api/User/login \
  -H "Content-Type: application/json" \
  -d '{ "userName": "your-user", "password": "your-password" }'

# 2. Call a protected endpoint with the returned token
curl https://localhost:7292/api/Armies/ -H "Authorization: Bearer <token>"
```

---

## Configuration

Secrets are **never committed**: `appsettings.*.json` files are git-ignored. Use **user-secrets** locally and **environment variables** in production.

| Key | Environment variable (production) | Description |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | PostgreSQL (Npgsql) connection string |
| `Jwt:Key` | `Jwt__Key` | JWT signing secret — use a long random value (64+ characters) |
| `Supabase:Url` | `Supabase__Url` | Supabase project URL |
| `Supabase:ServiceRoleKey` | `Supabase__ServiceRoleKey` | Supabase service-role key (**server-side only**) |
| `cors` (list) | `cors__0`, `cors__1`, … | Allowed front-end origins, e.g. `https://hervevandendrisse.com` |

**Supabase Storage:** create a **public** bucket named `images`. Uploaded files are stored under folders such as `users/avatars/` and their public URL is saved in the database.

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A **PostgreSQL** database (local or hosted)
- A **Supabase** project with a public `images` bucket
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

### Setup

```bash
git clone https://github.com/herve1986/GwEquivalent.Api.Host.git
cd GwEquivalent.Api.Host/GwEquivalent.Api.Host

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=gwequivalent;Username=postgres;Password=<password>"
dotnet user-secrets set "Jwt:Key" "<long-random-secret>"        # e.g. output of: openssl rand -base64 64
dotnet user-secrets set "Supabase:Url" "https://<project>.supabase.co"
dotnet user-secrets set "Supabase:ServiceRoleKey" "<service-role-key>"
```

Create the database schema (see [Database and migrations](#database-and-migrations)), then run:

```bash
dotnet run --project GwEquivalent.Api.Host
```

- API: <http://localhost:5082> · <https://localhost:7292>
- Swagger UI: <https://localhost:7292/swagger>

### Run the tests

```bash
dotnet test
```

---

## Database and migrations

Apply the migrations from the repository root:

```bash
dotnet ef database update \
  --project GwEquivalent.Infrastructure \
  --startup-project GwEquivalent.Api.Host
```

Add a new migration after changing an entity or configuration:

```bash
dotnet ef migrations add <MigrationName> \
  --project GwEquivalent.Infrastructure \
  --startup-project GwEquivalent.Api.Host
```

### Development seed data

`DbInitializer` applies the migrations and, if the database has no universe yet, inserts demo data: 3 universes (Warhammer 40,000, Age of Sigmar, Horus Heresy), armies with miniatures and STLs, quotes, and **two demo users**.

It only runs when the **`RESETDB`** compilation symbol is defined. In `GwEquivalent.Api.Host.csproj`, the Debug configuration contains `<!--RESETDB-->`: remove the comment markers to enable the seed locally.

> ⚠️ Use the seed for **local development only**. The demo users have known development passwords: never seed a production database with them (or change the passwords immediately).

Because `POST /api/User/` is protected, the **first account** must come from the dev seed or be inserted directly into the database.

---

## Docker

The `Dockerfile` is a multi-stage build (SDK image to build, ASP.NET runtime image to run). The container listens on port **10000** in `Production` mode.

```bash
docker build -t gwequivalent-api .

docker run -p 10000:10000 \
  -e ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..." \
  -e Jwt__Key="<long-random-secret>" \
  -e Supabase__Url="https://<project>.supabase.co" \
  -e Supabase__ServiceRoleKey="<service-role-key>" \
  -e cors__0="http://localhost:3000" \
  gwequivalent-api
```

---

## Deployment (Render + Supabase)

1. **Database & storage** — create a PostgreSQL database and a Supabase project (public `images` bucket). Apply the migrations against the production database with `dotnet ef database update` and the production connection string.
2. **Render** — create a **Web Service** from this repository using the **Docker** runtime (the root `Dockerfile` is used, port `10000`).
3. **Environment variables** — add the five keys from [Configuration](#configuration) in the Render dashboard (`ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Supabase__Url`, `Supabase__ServiceRoleKey`, `cors__0`).
4. **CORS** — set `cors__0` to the front-end origin (for example the portfolio or the Proxy Tactical front). Add `cors__1`, … for more origins.

> Free Render instances may spin down when idle, so the first request after a quiet period can be slow. Check the current free-tier conditions on the Render pricing page.

---

## Authentication

- `POST /api/User/login` checks the username and the **hashed password** (ASP.NET Core Identity `PasswordHasher`).
- On success the API returns a **JWT** signed with `Jwt:Key` (HMAC-SHA512), valid **6 hours**, carrying the user name and a unique token id.
- Every route is protected by `RequireAuthorization()` at the **route group** level; only `/login` allows anonymous access.
- Send the token on each request: `Authorization: Bearer <token>`.

---

## Roadmap

- Roles and permissions (admin / reader).
- Unit and integration tests for the slices (xUnit project already in place).
- Public read-only access to selected catalogue endpoints.
- Refresh tokens and shorter access-token lifetime.
- Pagination on list endpoints.
- Automatic migrations at startup in a controlled way (instead of a manual step).

---

## Author

**Hervé Vandendrisse** — junior full stack developer
🌐 [hervevandendrisse.com](https://hervevandendrisse.com) · 🐙 [github.com/herve1986](https://github.com/herve1986)

---

## License

© Hervé Vandendrisse. All rights reserved, unless a `LICENSE` file states otherwise.
