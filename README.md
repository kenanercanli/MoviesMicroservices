# MoviesMicroservices

Bilkent University – CTIS 465 Microservice Development with .NET
**Project Final Phase**

**Team member:** Ahmet Kenan Ercanlı (22203536) – GitHub: [github.com/kenanercanli](https://github.com/kenanercanli)

## Scope

- **CRUD operations** for Movies, Directors and Genres (Phase 1). The **MovieGenre** relational entity is managed through the `genreIds` property of a movie.
- **Authentication:** Users.API creates a JWT (5 minutes) and a refresh token (7 days) for the active users.
- **Authorization:** `[Authorize]`, `[Authorize(Roles = "Admin")]` and `[AllowAnonymous]` in the controllers (see [Endpoints](#endpoints-and-authorization)).
- **Gateway:** Ocelot API Gateway (Gateway.API) in front of Users.API and Movies.API.
- **Bonus:** filtered retrieval of movies with `POST /api/Movies/Filter`.
- **Optional client application:** Movies.Web, which sends all its requests to the gateway.

## Domain

**Movies microservice** (Movies.APP, Movies.API, `MoviesDB.db`)

| Entity | Properties |
|---|---|
| **Movie** | Id, Name (required, max 150), ReleaseDate (optional), TotalRevenue, DirectorId |
| **Director** | Id, FirstName (required, max 50), LastName (required, max 50), IsRetired |
| **Genre** | Id, Name (required, max 50) |
| **MovieGenre** | Id, MovieId, GenreId (relational entity) |

**Users microservice** (Users.APP, Users.API, `UsersDB.db`)

| Entity | Properties |
|---|---|
| **User** | Id, UserName, Password, FirstName, LastName, Gender, BirthDate, RegistrationDate, Score, IsOnline, StatusId, RefreshToken, RefreshTokenExpiration |
| **Role** | Id, Name (`Admin`, `User`) |
| **Status** | Id, Title (`Active`, `Inactive`) |
| **UserRole** | Id, UserId, RoleId (relational entity) |

Relationships:
- **Director 1 – many Movie** (a director has many movies, a movie has one director)
- **Movie many – many Genre** through the **MovieGenre** relational entity
- **Status 1 – many User**
- **User many – many Role** through the **UserRole** relational entity

## Project Structure

```
MoviesMicroservices.sln
├── CORE/           Base classes: Record, CommandResponse, Service, DbService
│                   Authentication: JWT models and JwtAuthService
├── Users.APP/      Domain, Features (Users, Roles, Statuses, Authentication), Migrations
├── Users.API/      Controllers (Tokens, Users, Roles, Statuses, UsersDb), UsersDB.db (SQLite)
├── Movies.APP/     Domain, Features (Movies, Directors, Genres), Migrations
├── Movies.API/     Controllers (Movies, Directors, Genres, MoviesDb), MoviesDB.db (SQLite)
├── Gateway.API/    Ocelot API Gateway, routes are in ocelot.json
└── Movies.Web/     Optional client: static files in wwwroot (HTML, Bootstrap, JavaScript)
```

```
Movies.Web / Swagger / .http ──> Gateway.API (5250) ──┬──> Users.API  (5220) ──> UsersDB
                                                      └──> Movies.API (5230) ──> MoviesDB
```

Technologies: ASP.NET Core Web API (.NET 8), Entity Framework Core 8 (SQLite, code first), MediatR, JWT Bearer Authentication, Ocelot, Swagger, CORS.

## How to Run

| Project | URL (`http` profile) | URL (`https` profile) |
|---|---|---|
| Users.API | http://localhost:5220/swagger | https://localhost:7220/swagger |
| Movies.API | http://localhost:5230/swagger | https://localhost:7230/swagger |
| Gateway.API | http://localhost:5250/api/movies | https://localhost:7250/api/movies |
| Movies.Web | http://localhost:5240 | https://localhost:7240 |

- **Visual Studio 2022:** open `MoviesMicroservices.sln`, right-click the solution, click **Configure Startup Projects**, select **Multiple startup projects**, set the **Action** of **Users.API**, **Movies.API**, **Gateway.API** and **Movies.Web** to **Start** and press **F5**. Both the http and https profiles work. The https profile needs the ASP.NET Core development certificate to be trusted (Visual Studio asks this on the first run).
- **Command line:** run each project in its own terminal (in the solution folder):
  ```
  dotnet run --project Users.API
  ```
  ```
  dotnet run --project Movies.API
  ```
  ```
  dotnet run --project Gateway.API
  ```
  ```
  dotnet run --project Movies.Web
  ```

The databases are included with sample data, so no migration is needed before the first run.

## Authentication

Sample users (created by the seed operation):

| User name | Password | Role |
|---|---|---|
| `admin` | `admin` | Admin |
| `user` | `user` | User |

1. Send the user name and password to `POST /api/Token` (through the gateway or in the Swagger page of Users.API):
   ```json
   {
     "userName": "admin",
     "password": "admin"
   }
   ```
   Response:
   ```json
   {
     "jwt": "Bearer eyJhbGciOi...",
     "refreshToken": "kY0c1b..."
   }
   ```
2. Send the `jwt` value (including `Bearer`) in the `Authorization` header of the other requests. In Swagger, click **Authorize** and paste the value. The same JWT is valid for both APIs since they use the same security key, issuer and audience.
3. When the JWT expires (401 response), send the last `jwt` and `refreshToken` values to `POST /api/RefreshToken` to get new ones. Each refresh token can be used only once.

Only the users with the **Active** status can get a token.

## Endpoints and Authorization

All the routes below are also available through the gateway (`http://localhost:5250`), except the seed operation of Users.API.

**Users.API**

| Method | Route | Who can execute |
|---|---|---|
| POST | `/api/Token`, `/api/RefreshToken` | Everyone |
| GET | `/api/Users` | Authenticated users |
| POST | `/api/Users` | Admin |
| GET, DELETE | `/api/Users/{id}` | Admin, or the user for his/her own account |
| PUT | `/api/Users` | Admin, or the user for his/her own account (role, status and score can only be changed by Admin) |
| GET, POST, PUT, DELETE | `/api/Roles` | Admin |
| GET | `/api/Statuses`, `/api/Statuses/{id}` | Authenticated users |
| POST, PUT, DELETE | `/api/Statuses` | Admin |
| GET | `/api/SeedDb` (only directly at port 5220) | Everyone, because it creates the first admin user |

**Movies.API** (`{entity}`: Movies, Directors, Genres)

| Method | Route | Who can execute |
|---|---|---|
| GET | `/api/{entity}` | Everyone (`[AllowAnonymous]`) |
| GET | `/api/{entity}/{id}` | Authenticated users |
| POST | `/api/Movies/Filter` | Authenticated users |
| POST, PUT | `/api/{entity}` | Admin |
| DELETE | `/api/{entity}/{id}` | Admin (a director having movies can't be deleted) |
| GET | `/api/SeedDb` | Admin |

Example movie create request body (`POST /api/Movies`), for `PUT` also send the `id`:

```json
{
  "name": "Oppenheimer",
  "releaseDate": "2023-07-21",
  "totalRevenue": 975594977,
  "directorId": 1,
  "genreIds": [ 4 ]
}
```

`directorId` and `genreIds` must be ids of existing records and at least one genre is required.

## Gateway

`Gateway.API/ocelot.json` maps each upstream path (the request sent to the gateway) to a downstream path of Users.API or Movies.API. The gateway only forwards the requests with their `Authorization` header, the JWT is validated by the APIs. The gateway uses the http addresses of the APIs, which are open in both launch profiles, therefore `UseHttpsRedirection` is not used in the APIs.

## Client (Movies.Web)

- Everyone can see the lists. After **Login**, movies can be filtered. The **New**, **Edit**, **Delete** and **Reset Sample Data** buttons are shown only to the Admin role.
- When the JWT expires, the client gets a new one with the refresh token automatically.

## Responses

Create, update and delete operations return a `CommandResponse`:

```json
{
  "isSuccessful": true,
  "message": "Movie created successfully.",
  "id": 7
}
```

| Status | When | Body |
|---|---|---|
| 200 OK | Successful get, list, filter, create, update or delete | Record(s) or `CommandResponse` (`id` of the created, updated or deleted record) |
| 204 No Content | Get by id finds no record; list or filter returns no records | Empty |
| 401 Unauthorized | No JWT is sent, or it is invalid or expired | Empty |
| 403 Forbidden | The user is authenticated but not in the required role | Empty |
| 404 Not Found | Token requests: wrong user name or password, inactive user, or invalid refresh token | `User not found!` |
| 400 Bad Request | Business rule errors: duplicate name, record not found on update or delete, director has movies (`"Director has relational movies!"`), director or genre not found on movie create or update | `CommandResponse` with `isSuccessful: false` and the error `message` (`id` is 0) |
| 400 Bad Request | Model validation errors (data annotations, checked automatically by `[ApiController]`), e.g. missing name or empty `genreIds` | ProblemDetails with an `errors` object, e.g. `"GenreIds": ["At least one genre is required!"]` |
| 500 Internal Server Error | Unexpected exceptions in the entity controllers | `CommandResponse` with a message such as `"An exception occured during MoviesPost."` |

`GET /api/SeedDb` returns 200 with the plain text `Database seed successful.`

## Filtering (`POST /api/Movies/Filter`)

All filter properties are optional, only the sent ones are applied. An empty body `{}` returns all movies (204 if no movie matches).

```json
{
  "name": "the",
  "directorId": 1,
  "genreId": 4,
  "releaseDateStart": "2000-01-01",
  "releaseDateEnd": "2015-12-31",
  "totalRevenueMin": 500000000,
  "totalRevenueMax": 1100000000
}
```

- `name`: movies whose names contain the value (case insensitive)
- `directorId`: movies of the director
- `genreId`: movies having the genre
- `releaseDateStart` / `releaseDateEnd`: release date range
- `totalRevenueMin` / `totalRevenueMax`: total revenue range

Notes:
- Swagger prefills every property with placeholder values (`"string"`, `0` and the current date), which filter out all movies (204). Delete the properties you don't use, or send `{}`.
- The inherited `id` property is ignored by the filter.

## Databases

- To reset the sample movies data, click **Reset Sample Data** in the client as admin or send `GET /api/SeedDb` to Movies.API with an admin JWT. To reset the users, send `GET http://localhost:5220/api/SeedDb`. The ids start from 1 again.
- To recreate a database from its code first migration (`v1`), stop the API, delete the `.db` file, then:
  - **Visual Studio (Package Manager Console):** set the API as the startup project and the APP as the **Default project**, then run `update-database`.
  - **Command line:** `dotnet ef database update -p Users.APP -s Users.API` or `dotnet ef database update -p Movies.APP -s Movies.API`.

## Sample Requests

`Gateway.API.http`, `Users.API.http` and `Movies.API.http` in the API projects contain sample requests. First send the token request, then paste the `jwt` value to the `@jwt` variable at the top of the file.
