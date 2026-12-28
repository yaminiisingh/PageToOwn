# PageToOwn

**Rent it. Read it. Love it? Keep it.**

An online book rental app. Readers pay per day, and once the rent reaches the book's price, the book is theirs.

## Features

- Browse, search and add books
- Rent and return books
- Multiple copies per book; a book is greyed out when all copies are rented
- Charge calculation: `min(days × rent per day, price)`
- "My rentals" page

## Tech stack

- **Backend:** ASP.NET Core (.NET 10), Entity Framework Core
- **Frontend:** Vue 3, Vue Router, Vite
- **Database:** SQL Server 2025 in Docker

## Run locally

You need the .NET 10 SDK, Node.js and Docker. On Apple Silicon, turn on Rosetta in Docker Desktop.

### 1. Database

Replace `<your-password>` with a strong password.

```bash
docker run --platform linux/amd64 -e ACCEPT_EULA=Y \
  -e 'MSSQL_SA_PASSWORD=<your-password>' -p 127.0.0.1:1433:1433 \
  -v mssql-data:/var/opt/mssql --name sql -d \
  mcr.microsoft.com/mssql/server:2025-latest
```

### 2. Backend

```bash
cd PageToOwn.Api
dotnet tool install --global dotnet-ef --version "10.*"
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=PageToOwn;User Id=sa;Password=<your-password>;TrustServerCertificate=True"
dotnet ef database update
dotnet run --urls http://localhost:5080
```

### 3. Frontend

In a second terminal:

```bash
cd pagetoown-web
npm install
npm run dev
```

Open the URL Vite prints (usually http://localhost:5173).

## API

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/books` | List books with availability |
| POST | `/api/books` | Add a book |
| GET | `/api/rentals` | List rentals and charges |
| POST | `/api/rentals` | Rent a book |
| POST | `/api/rentals/{id}/return` | Return a book |

## 📚 Documentation

For detailed technical documentation of the project, refer to the [`docs`](./docs/) folder.

The documentation covers:

- **API Documentation:** API endpoints, request/response structures, validations and business logic.
- **UI Documentation:** Screen descriptions, components, user interactions and workflows.
- **Database Documentation:** Database schema, tables and relationships.
- **Architecture:** Application architecture and frontend-to-backend data flow.

## Planned
- Unit tests for the charge calculation

---

Designed and built by **Yamini Singh** ([@yaminiisingh](https://github.com/yaminiisingh))
