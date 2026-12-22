# Clean code rules

Apply these to every piece of code you write or change in this project.

## Design principles
- **SRP**: one reason to change per class and method. If you need "and" to describe it, split it.
- **OCP**: extend behavior with new classes or methods instead of piling `if`/`switch` branches onto existing ones.
- **LSP / ISP**: keep interfaces small and focused (`IUserService`, `IOrderRepository`); don't force implementations to stub out members they don't need.
- **DIP**: depend on interfaces, never on concrete classes. Inject through the constructor and register in `Program.cs`.
- **DRY**: one source of truth for each piece of logic. Extract shared code instead of copying it.
- **KISS**: choose the simplest solution that works. No clever one-liners that hide intent.
- **YAGNI**: don't add code, parameters or abstractions "for later". Write only what the current task needs.
- **Law of Demeter**: avoid long chains through other objects (`a.B.C.D`). Ask the direct collaborator.
- Prefer composition over inheritance.

## Naming
- Use clear, descriptive names that reveal intent. No abbreviations or single letters, except in short lambdas.
- C# conventions: PascalCase for classes, methods, properties and constants; camelCase for parameters and locals; `_camelCase` for private fields (for example `_db`, `_orderService`, not `db` or `orderService`).
- Async methods end with `Async`.
- Booleans read as questions: `isValid`, `hasOrders`, `emailAlreadyExists`.
- Name things by domain meaning, not type: `pageSize`, not `skip` or `num`.

## Functions and classes
- Each method does one thing. Keep methods short; extract a helper when a method grows past ~20 lines or has nested logic.
- At most 3–4 parameters. Group more into a DTO or a parameter object (for example a product filter record).
- Prefer early returns (guard clauses) over deep `if` nesting.
- Avoid boolean flag parameters that switch behavior; write two methods instead.
- No side effects hidden in methods whose name suggests a query.
- Break complex conditions into well-named local variables or methods instead of long inline ternaries.

## C# practices
- Mark injected dependencies and fields that never change as `private readonly`.
- Use `var` when the type is obvious from the right-hand side; otherwise write the type.
- Respect nullable reference types. Don't silence warnings with `!`; handle the null.
- Don't write redundant code such as `return x == null ? null : x;`. Write `return x;`.
- Prefer expression-bodied members for one-line methods and properties.
- Use `record` for DTOs and immutable data. Use `const` / `static readonly` for fixed values.
- Use string interpolation, not concatenation.

## Async
- Use async all the way down. Never `.Result`, `.Wait()` or `async void` (except event handlers).
- Every I/O call (DB, HTTP, file) is async and awaited.
- Don't wrap a call in `async`/`await` just to return it. Return the `Task` directly when no work follows (as in `UserService`).

## Error handling
- Don't use exceptions for normal flow. Expected outcomes (not found, duplicate) are return values: `null`, `bool`, `bool?`.
- Catch only exceptions you can handle, and catch the specific type. Never use an empty `catch` or `catch (Exception)` that swallows errors.
- Translate data-layer exceptions (`DbUpdateException`) in the repository or service. Controllers shouldn't know about EF.
- Validate input at the boundary (controller or DTO). Fail fast with a clear `BadRequest`.
- Keep user-facing error messages in Hebrew and consistent in tone.

## Logging
- Use the injected `ILogger<T>`. Never use `Console.WriteLine`. If a class injects a logger, use it; otherwise remove the dependency.
- Log meaningful events and every caught exception, with context. Use structured templates: `_logger.LogWarning("User {UserId} not found", id)`, not interpolated strings.
- Use the right level: `Information` for normal events, `Warning` for expected problems, `Error` for failures.
- Never log passwords, tokens or other sensitive data.

## API and layers
- Keep the layering: Controller → Service → Repository. No DB access in controllers or services, and no HTTP types (`ActionResult`, status codes) in services or repositories.
- **Controllers are thin**: validate, call one service method, map the result, return a status. No business logic.
- **Services** hold business rules (for example password strength). **Repositories** only access data.
- Never expose entities from the API. Accept and return DTOs only, mapped through AutoMapper (`MyWebApi/Mapper.cs`).
- Return the correct status code: `200 Ok`, `201 CreatedAtAction`, `204 NoContent`, `400 BadRequest`, `401 Unauthorized`, `404 NotFound`, `409 Conflict`.
- Use RESTful routes: nouns, not verbs (`api/User/{id}`, not `api/GetUser`).

## Entity Framework
- Use `AsNoTracking()` for read-only queries.
- Load related data explicitly with `Include`/`ThenInclude`. Avoid N+1 queries; never query inside a loop.
- Filter, sort and page in the database (`Where`, `OrderBy`, `Skip`/`Take`) before `ToListAsync()`, not in memory.
- Select only what you need for large queries (`Select` into a DTO or projection).
- Call `SaveChangesAsync()` once per unit of work, not after every change.
- Build optional filters step by step (`if (x != null) query = query.Where(...)`) instead of one large ternary expression.

## Tidiness
- Don't leave commented-out code or debug leftovers (`//Console.WriteLine`). Delete them; git keeps the history.
- Remove unused `using` lines, variables, parameters, fields and methods.
- No magic numbers or strings. Use constants or configuration (as `PasswordStrength` does in appsettings.json).
- Comments explain *why*, not *what*. Don't add comments that repeat the code, and remove template comments (`// GET api/<...>`).
- Keep formatting consistent: 4-space indentation, braces on their own line, one blank line between members, spacing around `=` and `,`, no stray blank lines or misplaced `;`.

## Scope
- Clean the code you are touching. Don't refactor unrelated files without asking first.
- Don't edit generated code (`Entity/Models/*`, `Repository/JewlaryShopContext.cs`). It's regenerated by EF Core Power Tools.
- After cleaning, the solution must still build: `dotnet build MyWebApi.slnx`.
