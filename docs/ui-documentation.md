PageToOwn is a Vue single-page app for browsing books, estimating rental costs, renting and returning books, and managing a book catalogue. It uses the PageToOwn API for account, book, and rental data.

## Features

- Browse books and search by title, genre, or author.
- Filter the catalogue to show available books.
- View book details and estimate rent for a selected number of days.
- Register and log in; authenticated users can rent books and manage their rentals.
- Admin users can add books.
- View rental charges, return books, and see when the charge has reached the book’s price.

## Technology

- Vue 3 with `<script setup>` single-file components
- Vue Router with browser history
- Vite for development and production builds
- `fetch` for API requests

Node.js must meet the version declared in `package.json`: `^22.18.0` or `>=24.12.0`.

## Run locally

Start the backend API at `http://localhost:5080` first. The backend’s setup instructions are in the repository `README.md`.

Then, from `pagetoown-web`:

```bash
npm install
npm run dev
```

Open the local URL printed by Vite. During development, the Vite server proxies `/api` requests to `http://localhost:5080`, as configured in `vite.config.js`.

## Scripts

| Command           | Purpose                                                        |
| ----------------- | -------------------------------------------------------------- |
| `npm run dev`     | Start the Vite development server.                             |
| `npm run build`   | Compile and minify the app into the production build output.   |
| `npm run preview` | Preview a production build locally. Run `npm run build` first. |

## Pages and navigation

The routes are configured in `src/router/index.js`. There are no route guards: the pages can be opened whether or not a user is logged in.

| Route       | Page           | What it does                                                                                                                                               |
| ----------- | -------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `/`         | Books          | Loads the catalogue, supports search and filters, shows book details and a rental estimate, and lets Admin users add books. Implemented in `HomeView.vue`. |
| `/rental`   | My Rentals     | Lists the current user’s rentals and charges, and offers a return action for active rentals. Implemented in `RentalView.vue`.                              |
| `/login`    | Log in         | Submits credentials, saves the returned JWT, and navigates to the books page. Implemented in `LoginView.vue`.                                              |
| `/register` | Create account | Submits a name, email, and password, then navigates to login when registration succeeds. Implemented in `RegisterView.vue`.                                |

The shared navigation bar and login/logout controls are in `App.vue`. The app is mounted by `src/main.js`.

## Main user flows

### Browse and estimate a rental

The books page fetches `GET /api/books`. Search matches book titles; genre and author filters use values present in the loaded catalogue. The availability filter can show all books or only available ones.

Selecting **View book** opens a detail dialog. Its day slider is for estimating the charge only; it is not sent when a rental is created. The estimate is capped at the book’s price:

```
charge = min(selected days × rent per day, book price)
```

The API calculates the actual charge from the rental’s start time and, if returned, its return time.

### Register and log in

Registration sends `name`, `email`, and `password` to `POST /api/auth/register`. On success, the app takes the user to the login page.

Login sends `email` and `password` to `POST /api/auth/login`. The app stores the returned token in browser `localStorage` under `token`. The top navigation treats a stored token as logged-in state; **Log out** removes it.

### Rent and return books

Renting sends the selected `bookId` to `POST /api/rental`. The rental page loads the current user’s rentals from `GET /api/rental` and returns a rental using `POST /api/rental/{id}/return`.

The rental list shows the charge and whether it has reached the book’s price. It also distinguishes returned rentals from active rentals. The frontend displays “Yours to keep” based on the API’s `owned` value; it does not call a separate book-purchase endpoint.

### Add books as an Admin

The books page checks the JWT role and only displays **Add book** for a token whose role is `Admin`. Submitting the form sends book details to `POST /api/books`. The API enforces the Admin role independently of the frontend display.

## API requests and authentication

API calls use `fetch`. The shared helper in `src/api.js` provides:

- `authFetch(url, options)`, which attaches the stored token as a bearer token.
- `isAdmin()`, which reads the token’s role claim to control the Admin-only form’s visibility.

The frontend uses these API routes:

| Method | Route                     | Use                                |
| ------ | ------------------------- | ---------------------------------- |
| `POST` | `/api/auth/register`      | Register an account.               |
| `POST` | `/api/auth/login`         | Log in and receive a JWT.          |
| `GET`  | `/api/books`              | Load books and availability.       |
| `POST` | `/api/books`              | Add a book as an Admin.            |
| `GET`  | `/api/rental`             | Load the signed-in user’s rentals. |
| `POST` | `/api/rental`             | Rent a book.                       |
| `POST` | `/api/rental/{id}/return` | Return a rental.                   |

The rental API route is singular (`/api/rental`) because the backend controller is named `RentalController`. Backend behavior is documented in `RentalController.cs`, `BooksController.cs`, and `AuthController.cs`.

## Project structure

- `src/views/` — the books, rentals, login, and registration pages.
- `src/router/index.js` — client-side route definitions.
- `src/api.js` — bearer-token and Admin-role helpers.
- `src/App.vue` — shared navigation and app layout.
- `src/main.js` — app creation and mounting.
- `vite.config.js` — Vue plugin, `@` alias, and development API proxy.
- `index.html` — HTML entry point.

## Current implementation notes

- The development proxy targets `http://localhost:5080`; that backend must be running for API-backed pages to work.
- The frontend checks for HTTP `409` in a couple of error paths, but the inspected API currently returns `400` for duplicate registration and for a book with no available copies. Those responses may therefore appear as generic errors in the UI.
- The register page does not currently catch network errors, unlike the login page.
- The package scripts define development, build, and preview commands; no separate test or lint script is configured.
