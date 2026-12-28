## Overview

PageToOwn is a web application for browsing books, renting available copies, returning rentals, and managing a book catalogue. It uses a Vue frontend, an ASP.NET Core API, and SQL Server for persistence.

## System components

```
┌──────────────────────────────┐
│ Browser                      │
│ Vue 3 + Vue Router            │
│ Books, rentals, login, signup │
└──────────────┬───────────────┘
               │ HTTP / JSON
               │ /api/*
               ▼
┌──────────────────────────────┐
│ ASP.NET Core API             │
│ Controllers                  │
│ JWT authentication           │
│ Rental charge calculation    │
│ Entity Framework Core        │
└──────────────┬───────────────┘
               │ SQL
               ▼
┌──────────────────────────────┐
│ SQL Server                   │
│ Books, Users, Rentals        │
└──────────────────────────────┘
```

During local development, the Vue app runs on Vite and proxies `/api` requests to the API at `http://localhost:5080`. This is configured in `vite.config.js`. The API uses SQL Server through Entity Framework Core, configured in `Program.cs`.

## Frontend

The frontend is a Vue single-page application. `src/main.js` creates the Vue app and installs Vue Router. `App.vue` provides the shared navigation and login/logout controls.

Page routes are defined in `src/router/index.js`:

- `/` — book catalogue, search and filters, book details, rental estimates, and Admin book entry.
- `/rental` — the current user’s rentals, charges, and return actions.
- `/login` — obtains and stores an authentication token.
- `/register` — creates an account.

The page components are in `src/views/`. API calls use browser `fetch`; `src/api.js` contains helpers for attaching the bearer token and checking the token’s role for the Admin UI.

There is no separate frontend state-management library. Page data and UI state are maintained in Vue component state. The JWT is stored in browser `localStorage`.

## Backend

The ASP.NET Core application configures controllers, SQL Server, JWT bearer authentication, and authorization in `Program.cs`. Controllers handle HTTP requests and interact directly with `AppDbContext`; the project does not use a separate repository layer.

- `AuthController.cs` registers users and issues JWTs on successful login.
- `BooksController.cs` lists books and allows Admin users to add them.
- `RentalController.cs` rents and returns books and lists the authenticated user’s rentals.
- `RentalCharges.cs` calculates rental days, charges, and the `owned` indicator.

The API exposes an OpenAPI document in Development. It also configures static-file serving and an SPA fallback, so it can serve frontend assets when those assets are available in the API’s web root.

## Data model

Entity classes are in `Models/`; EF Core maps them to database tables.

```
Users  1 ───── * Rentals * ───── 1 Books
```

- A **Book** stores catalogue details, price, daily rent, and total copies.
- A **User** stores the account name, email, password hash, and role. New users default to `Reader`.
- A **Rental** associates a user with a book and records its start and optional return time.

A book’s availability is derived: it is available when its total copy count is greater than the number of unreturned rentals for that book. Rental charges are capped at the book’s price. The EF Core migration history is in `Migrations/`.

## Request and authentication flow

1. The frontend sends an HTTP request to an API route. During Vite development, `/api` is proxied to the backend.
2. For protected routes, the frontend sends the JWT in the `Authorization: Bearer <token>` header.
3. ASP.NET Core’s authentication middleware validates the token; authorization policies and controller attributes enforce access requirements.
4. The controller reads or updates data through EF Core and `AppDbContext`.
5. The API returns a JSON result or an HTTP error status, which the page displays or handles.

The login endpoint issues a JWT containing the user ID and role. Rental endpoints require authentication; adding a book requires the `Admin` role. The API does not expose an endpoint for changing a user’s role.

## Rental lifecycle

When a user rents a book, the API checks that the book exists and has an available copy, then creates a rental with the current UTC start time. The rent operation uses a database transaction and SQL Server locking hints while checking copy availability. Returning a rental sets its return time.

Charges are calculated from the rental duration, rounded up to whole days with a minimum of one day:

```
charge = min(days × rentPerDay, book price)
```

For an active rental, the calculation uses the current time. The API reports whether the calculated charge has reached the book’s price; the application does not implement a separate purchase or ownership-transfer operation.

## Configuration and local runtime

The local development setup uses three components:

| Component        | Typical local address                                | Role                                          |
| ---------------- | ---------------------------------------------------- | --------------------------------------------- |
| Vue/Vite         | Vite’s printed URL, commonly `http://localhost:5173` | Serves the frontend and proxies API requests. |
| ASP.NET Core API | `http://localhost:5080`                              | Handles API requests and database access.     |
| SQL Server       | `localhost:1433`                                     | Stores application data.                      |

The API connection string and JWT signing key must be supplied through configuration or a secrets provider; secret values should not be committed to source control. The repository’s local setup steps are in `README.md`.
