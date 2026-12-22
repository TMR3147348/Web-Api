---
name: add-endpoint
description: Add a new REST endpoint to an existing controller in this Web API, wiring every layer (repository, service, DTO, AutoMapper, controller, .http, and optionally the fetch client in wwwroot). Use this whenever the user asks to add, expose or create an API endpoint, route or action: GET by id, create, update, delete, search, filter, or "make the client able to call X", even if they don't say the word "endpoint".
argument-hint: "[HTTP method] [route] [what it does]"
---

# Add an endpoint

Request: $ARGUMENTS

Follow `.claude/rules/rest-api.md` and `.claude/rules/clean-code.md` throughout. This skill gives the order of work and this project's specifics; those rules give the standards.

## 1. Pin down the contract first
Before writing code, settle and state in one short block:
- Method and route, as REST (`GET api/Category/{id}`, not `api/Category/getById`)
- Request DTO (if any) and response DTO
- Every status code it returns, and the Hebrew message for each error

If the request is ambiguous (for example which fields an update may change), ask. A wrong contract is costlier to fix than a question.

## 2. Work from the bottom up
Each layer must compile against the one below it, so go in this order:

1. **Repository**: add the method to `Repository/I<Name>Repository.cs`, then implement it in `<Name>Repository.cs`.
   - Reads: `AsNoTracking()`, plus `Include` for every navigation property the DTO maps (otherwise the mapped value is empty).
   - Return `null` for not found. On update, return `bool?`: `null` = not found, `false` = conflict.
   - Catch `DbUpdateException` here when an expected case (such as a missing foreign key) causes it, and turn it into a return value.
2. **Service**: add it to `Services/I<Name>Service.cs` and `<Name>Service.cs`. Business rules go here; otherwise return the repository `Task` directly.
3. **DTO**: add `record`s in `MYDTO/<Name>DTO.cs`. Use separate request and response records when their fields differ. Never expose the entity.
4. **Mapping**: add `CreateMap` entries in `MyWebApi/Mapper.cs`. Use `ForCtorParam` for fields that come from navigation properties (see the existing `ProductDTO` mapping).
5. **Controller**: add the action in `MyWebApi/Controllers/<Name>Controller.cs`. Keep it thin: validate → call one service method → map → return the exact status code. `CreatedAtAction` for creations, `NoContent` for update or delete.
6. **DI**: only for a new service or repository, register it with `AddScoped` in `MyWebApi/Program.cs`.

## 3. Make it callable
- Add a request for the endpoint to `MyWebApi/MyWebApi.http` using `{{MyWebApi_HostAddress}}`, with a realistic body where needed.
- If the user wants the page to call it, add the `fetch` code in `MyWebApi/wwwroot/*.js` following `rest-api.md`: shared helper, consistent `api/<Name>` URL, the server's Hebrew message shown on errors.

## 4. Verify
- Run `dotnet build MyWebApi.slnx`. If errors appear in files you didn't touch, report them as already existing and don't fix them silently.
- Finish with a short summary: the contract (method, route, codes) and a list of changed files.

## Things that break easily here
- Forgetting the interface method. The class compiles, but the controller can't see it.
- Mapping a navigation property without an `Include`, which silently returns an empty string.
- Editing generated code (`Entity/Models/*`, `Repository/JewlaryShopContext.cs`). Don't. If the endpoint needs a schema change, stop and tell the user.
