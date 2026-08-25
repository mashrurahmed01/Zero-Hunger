<h1 align="center">🍽️ ZeroHunger API</h1>
<p align="center">
<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/Entity%20Framework-Core-512BD4?logo=dotnet&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white" alt="JWT" />
  <img src="https://img.shields.io/badge/Architecture-3%20Layer-0A66C2" alt="3-Layer Architecture" />
</p>
ASP.NET Core Web API for coordinating surplus food collection from restaurants and distribution to people in need. An NGO admin assigns employees to pick up food before it expires and record where it was distributed.

## Features

- **JWT authentication** with role-based access (`Admin`, `Restaurant`, `Employee`)
- **Restaurant registration** and food collection requests with expiry (`PreserveUntil`)
- **Admin workflow** to accept pending requests and assign available employees
- **Employee workflow** to mark food collected and complete distribution
- **Role-scoped listing** of collection requests (each role sees only what they should)
- Layered architecture: API → BLL → DAL

## Tech stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core (`net10.0`) |
| Business | AutoMapper, JWT tokens |
| Data | Entity Framework Core + SQL Server |
| Auth | JWT Bearer |

## Solution structure

```
ZeroHungerAPI/
├── ZeroHunger/          # Web API (controllers, auth, DI)
├── BLL/                 # Services, DTOs, AutoMapper profiles
├── DAL/                 # EF Core DbContext, entities, repositories
└── ZeroHungerAPI.slnx
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server
- (Optional) Postman / Insomnia for trying the endpoints

## Getting started

### 1. Clone and restore

```bash
git clone https://github.com/mashrurahmed01/Zero-Hunger
cd ZeroHungerAPI
dotnet restore
```

### 2. Configure the database

Update the connection string in `ZeroHunger/appsettings.json`:

```json
"ConnectionStrings": {
  "DbConn": "Server=(localdb)\\MSSQLLocalDB; Database=ZeroHungerDB; Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Ensure the `ZeroHungerDB` database exists and matches the EF model (Admins, Restaurants, Employees, CollectionRequests, Distributions). Adjust the server name if you are not using LocalDB.

### 3. Run the API

```bash
dotnet run --project ZeroHunger
```

By default the app listens on:

- `http://localhost:5067`
- `https://localhost:7173`

On first run, a default NGO admin is seeded if the Admins table is empty.

### Default admin

| Field | Value |
|-------|--------|
| Email | `admin@zerohunger.org` |
| Password | `Admin@123` |

## Roles

| Role | Responsibilities |
|------|------------------|
| **Admin** | Enroll employees, view restaurants/employees, accept collection requests and assign staff |
| **Restaurant** | Register, create collection requests, view own profile and requests |
| **Employee** | Collect assigned food and complete distribution |

## Collection request lifecycle

```
Pending → Accepted → Collected → Completed
```

1. **Restaurant** creates a request (`Pending`)
2. **Admin** accepts it and assigns an available employee (`Accepted`; employee marked unavailable)
3. **Employee** marks food as collected (`Collected`)
4. **Employee** completes with distribution location/notes (`Completed`; employee becomes available again)

## Authentication

Most endpoints require a Bearer token from login:

```http
Authorization: Bearer <token>
```

### Login

```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "admin@zerohunger.org",
  "password": "Admin@123"
}
```

Response includes `token`, `role`, `id`, `name`, and `email`.

## API reference

### Auth (`/api/Auth`)

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/login` | Anonymous | Login (any role) |
| `POST` | `/register/restaurant` | Anonymous | Register a restaurant |
| `POST` | `/register/employee` | Admin | Enroll an employee |

**Register restaurant body**

```json
{
  "name": "Green Cafe",
  "address": "12 Main St",
  "contact": "01700000000",
  "email": "cafe@example.com",
  "password": "secret1"
}
```

**Register employee body**

```json
{
  "name": "Rahim",
  "phone": "01800000000",
  "email": "rahim@zerohunger.org",
  "password": "secret1"
}
```

### Collection requests (`/api/CollectionRequests`)

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/` | Any authenticated | List requests for the current role |
| `GET` | `/{id}` | Any authenticated | Get one request (ownership rules apply) |
| `POST` | `/` | Restaurant | Create a collection request |
| `POST` | `/{id}/accept` | Admin | Accept and assign an employee |
| `POST` | `/{id}/collect` | Employee | Mark as collected |
| `POST` | `/{id}/complete` | Employee | Record distribution and complete |

**Create request body**

```json
{
  "foodDescription": "Cooked rice and curry",
  "quantity": 25.5,
  "preserveUntil": "2026-08-26T22:00:00"
}
```

**Accept body**

```json
{
  "employeeId": 1
}
```

**Complete body**

```json
{
  "location": "Community center, Block A",
  "notes": "Distributed to 40 people"
}
```

### Restaurants (`/api/Restaurants`)

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/` | Admin | List all restaurants |
| `GET` | `/me` | Restaurant | Current restaurant profile |
| `GET` | `/{id}` | Admin | Restaurant by id |

### Employees (`/api/Employees`)

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/` | Admin | List all employees |
| `GET` | `/available` | Admin | List available employees |

## Example flow

1. Log in as admin → get token  
2. `POST /api/Auth/register/employee` with admin token  
3. Register a restaurant via `POST /api/Auth/register/restaurant`  
4. Log in as restaurant → `POST /api/CollectionRequests`  
5. Log in as admin → `GET /api/Employees/available` → `POST /api/CollectionRequests/{id}/accept`  
6. Log in as employee → `POST /api/CollectionRequests/{id}/collect` → `POST /api/CollectionRequests/{id}/complete`


