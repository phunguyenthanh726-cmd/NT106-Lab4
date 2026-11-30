# API reference (verified)

Documentation site: <https://nt106.uitiot.vn/docs>
OpenAPI URL: <https://nt106.uitiot.vn/openapi.json>

Both URLs timed out during this task, so the OpenAPI specification could not be downloaded. No `docs/openapi.json` file was created. Only the endpoint details explicitly confirmed for Lab 4 are recorded below; other feature endpoints and response schemas remain unverified.

| Method | Endpoint | Verified request | Verified response |
|---|---|---|---|
| `POST` | `/auth/token` | `multipart/form-data` fields `username` and `password` | On success, contains `access_token` and `token_type`; on login failure, contains `detail` |
| `GET` | `/api/v1/user/me` | Authorization header using the received access token | Response schema not verified |

## Notes

- Use the returned `token_type` together with `access_token` when constructing the Authorization header. The API documentation was unavailable to verify further header details.
- The endpoints, methods, request bodies, response schemas, and pagination parameters for registration, adding/deleting foods, community/personal food lists, and random food selection have not been verified. Do not call or implement those operations until the official API documentation is reachable.
- HTTP status codes and any additional error response formats have not been verified.
