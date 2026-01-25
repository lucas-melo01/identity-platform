# Identity Platform

## 🔐 A Modern Authentication & Authorization Platform

This project is a **production-ready Identity Platform** designed to demonstrate strong backend engineering skills using **.NET, Clean Architecture, JWT, Refresh Tokens, Redis, SQL Server and Entity Framework Core**.

It was built with **real-world scalability, security and maintainability** in mind and is suitable for **enterprise, SaaS and multi-tenant systems**.

---

## 📌 Project Goals

* Provide **secure authentication** using JWT Access Tokens
* Implement **Refresh Token rotation** with Redis + SQL
* Support **multi-tenancy**
* Follow **Clean Architecture principles**
* Be **easy to evolve, test and scale**
* Serve as a **strong international portfolio project**

---

## 🧱 Architecture Overview

The solution follows **Clean Architecture**, separating responsibilities into well-defined layers.

```
┌──────────────────────────┐
│        API Layer         │
│  Controllers / Filters   │
└─────────────▲────────────┘
              │
┌─────────────┴────────────┐
│     Application Layer    │
│  Use Cases / Handlers    │
│  Interfaces / Contracts  │
└─────────────▲────────────┘
              │
┌─────────────┴────────────┐
│        Domain Layer      │
│  Entities / Rules        │
│  Value Objects           │
└─────────────▲────────────┘
              │
┌─────────────┴────────────┐
│    Infrastructure Layer │
│  EF Core / Redis / SQL  │
└──────────────────────────┘
```

### Why Clean Architecture?

* Business rules are **framework-agnostic**
* Easy to replace infrastructure (SQL, Redis, Auth)
* High testability
* Clear separation of concerns

---

## 📂 Solution Structure

```
IdentityPlatform
│
├── IdentityPlatform.API
│   ├── Controllers
│   ├── Middlewares
│   └── Program.cs
│
├── IdentityPlatform.Application
│   ├── Auth
│   │   ├── LoginHandler.cs
│   │   ├── RefreshTokenHandler.cs
│   │   ├── Commands
│   │   └── Interfaces
│   ├── Security
│   └── Users
│
├── IdentityPlatform.Domain
│   ├── Users
│   ├── Auth
│   │   └── RefreshToken.cs
│   └── Shared
│
├── IdentityPlatform.Infrastructure
│   ├── Persistence
│   │   ├── IdentityDbContext.cs
│   │   ├── Migrations
│   │   └── Repositories
│   ├── Cache
│   │   └── Redis
│   └── Security
│
└── IdentityPlatform.Shared
```

---

## 🔑 Authentication Flow

### 1️⃣ Login

1. User sends email + password
2. Password is validated using a secure hashing service
3. JWT Access Token is generated
4. Refresh Token is created and stored

```
POST /auth/login
```

📌 **Access Token**

* Short-lived
* Used to access protected APIs

📌 **Refresh Token**

* Long-lived
* Stored in **SQL Server**
* Cached in **Redis**

---

## 🔁 Refresh Token Flow

```
POST /auth/refresh
```

### How it works:

1. Client sends Refresh Token
2. System validates token existence and expiration
3. Old token is revoked
4. New Access Token + Refresh Token are generated
5. Token rotation prevents replay attacks

🛡️ **Security Benefits**

* Token reuse detection
* Automatic revocation
* Session control

---

## 🧠 Refresh Token Design

Each Refresh Token contains:

* Token value (GUID)
* UserId
* TenantId
* Expiration date
* Revocation status
* Creation metadata

```text
RefreshToken
├── Id
├── Token
├── UserId
├── TenantId
├── ExpiresAt
├── RevokedAt
└── IsActive
```

---

## ⚡ Redis Strategy

Redis is used as a **high-speed cache** for refresh token validation.

### Why Redis?

* Ultra-low latency
* Reduces database load
* Ideal for session/token data

### Cache Strategy

* Key: `refresh_token:{token}`
* TTL synced with token expiration
* Cache-aside pattern

📉 **Fallback**: If Redis is unavailable, SQL Server is used

---

## 🗄️ Persistence Layer

* **SQL Server** as the primary database
* **Entity Framework Core** with Migrations
* Fully controlled schema evolution

### Tables

* Users
* RefreshTokens
* Tenants

---

## 🔒 Security Practices

* Password hashing (BCrypt / PBKDF2 compatible)
* JWT signed with symmetric key
* Short-lived access tokens
* Refresh token rotation
* No sensitive data inside JWT payload

---

## 🧪 Testing Strategy

* Manual integration tests via Postman
* End-to-end auth flow validation
* Token expiration and revocation tests

📌 Easily extensible to:

* Unit tests
* Integration tests
* Contract tests

---

## 🛠️ Technologies Used

* **.NET 8**
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **SQL Server**
* **Redis**
* **JWT Bearer Authentication**
* **Clean Architecture**
* **CQRS-style handlers**

---

## 🌍 Multi-Tenancy Support

* TenantId propagated via JWT claims
* Data isolation at repository level
* Ready for SaaS environments

---

## 📈 Scalability & Evolution

This project is designed to evolve into:

* OAuth2 / OpenID Connect Provider
* SSO platform
* Distributed microservices auth
* Event-driven session revocation

---

## 📸 Visual Aids (Suggested)

```markdown
![Auth Flow](docs/images/auth-flow.png)
![Clean Architecture](docs/images/clean-architecture.png)
![Refresh Token Rotation](docs/images/refresh-token-rotation.png)
```

---

## 🚀 Final Notes

This project demonstrates:

* Strong backend fundamentals
* Real-world authentication patterns
* Enterprise-grade architecture
* Security-first mindset

It is intentionally built **beyond CRUD**, focusing on **auth complexity, correctness and scalability**.

---

**Author:** Lucas Melo
**Focus:** Backend Engineering | Distributed Systems | Security

---

## 🚧 Recent Changes

Quick summary of recent changes:

- Exposed endpoints on Swagger UI (`/swagger`). Added `Swashbuckle.AspNetCore` reference in `IdentityPlatform.API` project.
- Strengthened validations:
  - Cannot register a `User` without a valid and active `Tenant`. (`RegisterUserHandler` validates tenant existence/state).
  - `Login` only works for users already registered in a valid/active tenant. (`LoginHandler` validates tenant + user + password).
- Referential integrity added in `IdentityDbContext`: `Users.TenantId` has FK to `Tenants.Id`.

---

## 🔄 How to Run Locally

1. Restore packages and build:

```
dotnet restore
dotnet build
```

2. Generate and apply migration for the FK (run on the machine with the database configured):

```
cd IdentityPlatform.Infrastructure
dotnet ef migrations add AddTenantForeignKey -p ../IdentityPlatform.Infrastructure/IdentityPlatform.Infrastructure.csproj -s ../IdentityPlatform.API/IdentityPlatform.API.csproj -o Migrations
cd ..
dotnet ef database update -p IdentityPlatform.Infrastructure/IdentityPlatform.Infrastructure.csproj -s IdentityPlatform.API/IdentityPlatform.API.csproj
```

> Note: If you prefer, you can create the migration from the root project by adjusting the `-p` and `-s` parameters according to your configuration.

3. Run the API:

```
dotnet run --project IdentityPlatform.API
```

Open Swagger UI at `http://localhost:<port>/swagger` (the port is displayed in the console when running the API).

## ⚙️ Quick Tests Suggested

- Create a `Tenant` via `POST /tenants` on Swagger.
- Create a `User` via `POST /users` with returned `TenantId`; if `TenantId` is invalid or tenant inactive, the operation should fail.
- Try `POST /auth/login` with the created user credentials — should return `accessToken` + `refreshToken`.

If you want, I can:

- Generate the migration in the workspace (file) for you.
- Configure JWT authentication in Swagger UI (Authorize button) to test protected endpoints.
