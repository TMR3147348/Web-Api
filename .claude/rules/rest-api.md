---
paths:
  - "MyWebApi/wwwroot/**/*.js"
  - "MyWebApi/wwwroot/**/*.html"
  - "MyWebApi/Controllers/**/*.cs"
  - "MyWebApi/MyWebApi.http"
---

# REST API rules

Apply these whenever you write or change code that calls the API (mainly `fetch` in `wwwroot`) or that defines API endpoints (controllers).

## Resources and URLs
- URLs name resources (nouns), not actions: `api/User/5`, not `api/getUser?id=5`.
- Use one consistent base path and casing for every call: `api/User` (matching `[Route("api/[controller]")]`). Never mix `API/` and `api/`.
- Identify a single resource with a path segment (`api/User/{id}`). Use the query string only for filtering, sorting and paging (`api/Product?minPrice=10&position=2`).
- Nest only for real ownership, at most one level: `api/User/{id}/orders`.
- Don't hard-code a URL in several places. Define base URLs as constants once (`const USERS_URL = "api/User";`).

## HTTP methods
- `GET`: read only. No side effects, no body.
- `POST`: create a resource (or a non-resource action such as login). Returns `201 Created` with a `Location` header (`CreatedAtAction`) for creations.
- `PUT`: update the resource at `/{id}`. The id comes from the URL; don't rely on an id in the body.
- `DELETE`: remove the resource at `/{id}`. Returns `204 No Content`.
- Use the method that matches the intent. Never use `GET` to change data or `POST` for a plain read.

## Status codes
- Server: return the precise code: `200`, `201`, `204`, `400` (invalid input), `401` (bad credentials), `404` (not found), `409` (conflict, e.g. duplicate email), `500` only for unexpected errors.
- Client: branch on `response.status`, not just `response.ok`, when the cases need different handling (e.g. 404 vs 409).
- Client: on an error, read and show the server's message (`await response.text()`), which is already in Hebrew. Don't replace it with a generic "error".
- Don't call `response.json()` on `204 No Content` or on error responses that return plain text.

## Requests (fetch)
- Wrap repeated logic in one helper, for example `apiRequest(url, method, body)`, that sets `Content-Type: application/json`, stringifies the body, checks the status and parses the response. Don't copy-paste `fetch` options in every function.
- Send JSON with `Content-Type: application/json` and `JSON.stringify(body)`. Only send a body with `POST`/`PUT`.
- Send only the fields the endpoint's DTO expects, with names that match the DTO's properties (camelCase).
- For PUT, send only the fields the user changed; the server keeps null fields unchanged. Don't GET the resource just to merge it into the update.
- Encode user input that goes into a URL with `encodeURIComponent`, or build query strings with `URLSearchParams`.

## Error handling (client)
- Wrap every call in `try/catch`. Network failures throw; HTTP errors don't, so handle both.
- Handle errors in one consistent way (one function that shows the message to the user). Don't mix `throw` in some functions and `alert` in others.
- Never leave a failed request silent, and never show raw stack traces or technical details to the user.

## Data and security
- The API accepts and returns DTOs only, never EF entities.
- Never return passwords or other secrets in a response, and never store them in `sessionStorage`/`localStorage`. Store only what the page needs (for example the user id).
- Don't put passwords or other sensitive data in the URL or the query string. Send them in the request body.
- Don't log request or response bodies that contain passwords (`console.log`).

## Consistency
- The same kind of response has the same shape everywhere (for example paging always returns `{ items, totalCount }`).
- When you add or change an endpoint, update the client calls and `MyWebApi/MyWebApi.http` to match.
