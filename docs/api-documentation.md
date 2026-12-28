All endpoints use the `/api` prefix. Requests and responses use JSON unless noted. Authenticated endpoints require `Authorization: Bearer <token>`.

### Authentication

| Method | Route                | Access | Function                                                                                                                                                                                                                                      |
| ------ | -------------------- | ------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `POST` | `/api/auth/register` | Public | Registers a reader account. Trims and lowercases the email, requires a password of at least 6 characters, and rejects an email that is already registered. Passwords are stored as hashes. Returns `200 OK` with no response body on success. |
| `POST` | `/api/auth/login`    | Public | Verifies the email and password. On success, returns a signed JWT valid for one hour, containing the user ID and role. Returns `401 Unauthorized` for invalid credentials.                                                                    |

**Register request**

```json
{
  "name": "Yamini Singh",
  "email": "yamini@example.com",
  "password": "example-password"
}
```

**Login request**

```json
{
  "email": "yamini@example.com",
  "password": "example-password"
}
```

**Login response**

```json
{
  "token": "<jwt>"
}
```

### Books

| Method | Route        | Access     | Function                                                                                                                                                                                  |
| ------ | ------------ | ---------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `GET`  | `/api/books` | Public     | Lists books, including title, author, price, daily rental rate, copy count, summary, genre, and current availability. A book is available when at least one copy is not currently rented. |
| `POST` | `/api/books` | Admin role | Adds a book. Requires a non-empty title, positive price and daily rental rate, and at least one copy. The server generates the book ID. Returns `201 Created` with the created book.      |

**Add-book request**

```json
{
  "title": "Example Book",
  "author": "Writer",
  "price": 200.0,
  "rentPerDay": 1.5,
  "summary": "A short description.",
  "genre": "Fiction",
  "totalCopies": 3
}
```

The `POST /api/books` endpoint requires a JWT with the `Admin` role. Newly registered users default to `Reader`; this API does not provide an endpoint to change a user’s role.

### Rentals

All rental routes require authentication. Rental operations apply to the authenticated user.

| Method | Route                      | Access        | Function                                                                                                                                                                                             |
| ------ | -------------------------- | ------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `POST` | `/api/rentals`             | Authenticated | Rents a copy of the requested book. Returns the new rental ID. Returns `404` if the book does not exist and `400` if all copies are already rented.                                                  |
| `GET`  | `/api/rentals`             | Authenticated | Lists the current user’s rentals with book title, user name, rental days, calculated charge, whether the charge has reached the book’s price, and return date.                                       |
| `POST` | `/api/rentals/{id}/return` | Authenticated | Returns the specified rental owned by the current user. Sets its return time and returns the rental. Returns `404` if it does not exist or belong to the user, and `400` if it was already returned. |

**Rent request**

```json
{
  "bookId": 12
}
```

**Rent response**

```json
{
  "id": 34
}
```

Rental charges are calculated as `min(days × rentPerDay, book price)`. Days are rounded up, with a minimum of one day; `days` and `charge` in the rental list reflect the current time for an unreturned rental.

### Authentication and API notes

- Public endpoints: `GET /api/books`, `POST /api/auth/register`, and `POST /api/auth/login`.
- The other endpoints require a valid bearer token. The books creation endpoint additionally requires the `Admin` role.
- In development, the API exposes an OpenAPI document through ASP.NET Core’s OpenAPI mapping; there is no Swagger UI configured in the inspected startup code.
