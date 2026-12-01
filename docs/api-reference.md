# Bai7 local API reference

This API is a student-built replacement for the official UIT API, approved by the instructor because `nt106.uitiot.vn` was unavailable. These endpoints are implemented by `Bai7.Api`; they are not UIT API endpoints.

## Run and documentation

- Run from the repository root: `dotnet run --project Bai7.Api\Bai7.Api.csproj --launch-profile https`
- HTTPS base URL: `https://localhost:7137`
- Swagger UI: `https://localhost:7137/swagger`
- OpenAPI JSON: `https://localhost:7137/swagger/v1/swagger.json`
- Built-in OpenAPI JSON: `https://localhost:7137/openapi/v1.json`
- Health check: `GET https://localhost:7137/health`
- The first launch creates a SQLite database at `%LOCALAPPDATA%\Bai7.Api\bai7.db`. Set `ConnectionStrings__DefaultConnection` to override it.
- In Development, a cryptographically random JWT signing key is generated in memory on every server start. Tokens expire after one hour and become invalid after restart. Outside Development, configure the `Jwt__SigningKey` environment variable; it must contain at least 32 UTF-8 bytes.

## Authentication

### `POST /auth/register`

Public. Accepts `application/json`. Username is 3–50 characters (`a-z`, `A-Z`, digits, `.`, `_`, `-`); password is 8–128 characters; full name is required and up to 100 characters; email is required and must be valid.

Request:

```json
{
  "username": "student_a",
  "password": "example-password",
  "fullName": "Student A",
  "email": "student.a@example.test"
}
```

Returns `201 Created` with a safe user object; `409 Conflict` if the username is already taken. Password and password hash are never returned.

Response example:

```json
{
  "id": 1,
  "username": "student_a",
  "fullName": "Student A",
  "email": "student.a@example.test",
  "createdAt": "2026-12-01T10:00:00Z"
}
```

### `POST /auth/token`

Public. Accepts `multipart/form-data` with fields `username` and `password` (compatible with the existing Client `AuthService`).

Success response `200 OK`:

```json
{
  "access_token": "<signed-jwt>",
  "token_type": "Bearer",
  "expires_at": "2026-12-01T10:00:00Z"
}
```

Invalid credentials return `401 Unauthorized` with a `detail` message.

### `GET /api/v1/user/me`

Requires `Authorization: Bearer <access_token>`. Returns `id`, `username`, `fullName`, `email`, and `createdAt`; never returns password data. Invalid or expired tokens return `401 Unauthorized`.

Response example:

```json
{
  "id": 1,
  "username": "student_a",
  "fullName": "Student A",
  "email": "student.a@example.test",
  "createdAt": "2026-12-01T10:00:00Z"
}
```

## Food endpoints

All `/api/v1/foods` endpoints require `Authorization: Bearer <access_token>`. The server derives the current user ID from the validated JWT; request bodies cannot select an owner.

### `GET /api/v1/foods?page=1&pageSize=10`

Returns the community food list, ordered by `createdAt` then `id`. `page` starts at 1; `pageSize` is 1–100. Values below the allowed range or `pageSize` above 100 return `400 Bad Request`; a page beyond the current final page is normalized to that final page. Empty data returns page 1 of 1, with `totalCount: 0` and `items: []`.

### `GET /api/v1/foods/me?page=1&pageSize=10`

Same pagination response, filtered to the authenticated user.

Page response:

```json
{
  "items": [
    {
      "id": 1,
      "userId": 1,
      "name": "Phở bò",
      "description": "Phở nóng",
      "price": 55000,
      "address": "Quận 1",
      "imageUrl": "",
      "contributorName": "Student A",
      "createdAt": "2026-12-01T10:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

### `POST /api/v1/foods`

Requires authentication. Accepts `application/json`; `name` is required (1–120 chars), `description` up to 1000 chars, `price` from 0 to 1,000,000,000, `address` up to 300 chars, and `imageUrl` must be a URL if supplied (up to 2048 chars). The owner and `createdAt` are assigned by the server.

Request:

```json
{
  "name": "Phở bò",
  "description": "Phở nóng",
  "price": 55000,
  "address": "Quận 1",
  "imageUrl": ""
}
```

Returns `201 Created` with a food response. Invalid input returns `400 Bad Request`.

### `DELETE /api/v1/foods/{id}`

Requires authentication. Returns `204 No Content` for the owner, `403 Forbidden` when another user owns the item, and `404 Not Found` when the ID does not exist.

### `GET /api/v1/foods/random`

Requires authentication. Selects from all community rows, not just one page. Returns one food object or `404 Not Found` when the community list is empty.

### `GET /api/v1/foods/me/random`

Requires authentication. Selects from all rows owned by the current user. Returns one food object or `404 Not Found` when the user has not contributed any food.

## `GET /health`

Public. Checks that the API can connect to SQLite. Returns `200 OK` with `{"status":"healthy"}` or `503 Service Unavailable` if the database cannot be reached.

## Security and local data

Passwords are stored as ASP.NET Core Identity password hashes. JWT tokens are signed using HMAC-SHA256 and validated for signature, issuer, audience, and expiration. HTTPS certificate validation is not disabled. The default SQLite file is outside the repository; do not commit database files.
