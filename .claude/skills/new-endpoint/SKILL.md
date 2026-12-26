---
name: new-endpoint
description: Add a new API endpoint or resource to this Web API (controller action, service, repository, DTO, AutoMapper map, DI registration). Use whenever the user asks to create, add or build an endpoint, route, controller or CRUD for a resource. It always stops to plan the DTO with the user before writing code.
---

# Create a new endpoint

Follow the rules in `CLAUDE.md` (clean code, REST) throughout. The layering is **Controller → I\*Service → I\*Repository → ManagementDbContext**. Mapping lives in the repository.

## Step 1: Understand the request

Work out the following from the request and the code:
- The resource.
- The HTTP method and route.
- Which entity and table are involved (`Entities/`, `Repositories/ManagementDbContext.cs`).
- Whether a controller, service or repository already exists that should get the new method, rather than a new one.

Read the existing entity and any related DTOs.

## Step 2: STOP and plan the DTO with the user (mandatory)

Do not write any code yet. Present a DTO proposal and ask the user about it with AskUserQuestion, or as a plain question if that tool is unavailable. Then wait for the answer. Cover:

- **Request vs. response:** one DTO, or separate `XRequestDto` and `XResponseDto`, as with `UserRequestDto` and `UserResponseDto`.
- **Fields:** which entity properties are included and which are hidden. Never expose passwords or internal fields. Consider whether the request needs an `Id`, and whether nested or related data (for example a category name or order items) should be flattened or nested.
- **Shape:** a positional `record`, as existing DTOs use, and the names and types of its fields.
- **Mapping:** which names differ from the entity and so need `ForMember` or `ForCtorParam`, and whether `ReverseMap()` is appropriate.
- **Validation:** required fields, lengths and ranges (data annotations).

Show the proposed record(s) as code in the question. Iterate until the user approves. Only then continue.

## Step 3: Implement, bottom-up

1. **DTO** in `DTOs/`, exactly as agreed.
2. **AutoMapper:** add `CreateMap` in `WEB-API/Mapper.cs`. Never map by hand when AutoMapper can do it.
3. **Repository:** add the method to `Repositories/I<Name>Repository.cs` and its implementation.
   - Inject `ManagementDbContext` and `IMapper` through the constructor.
   - Use EF async APIs (`ToListAsync`, `FirstOrDefaultAsync`, `AddAsync`, `SaveChangesAsync`).
   - Return `null` for "not found". Don't throw.
4. **Service:** add the method to `Services/I<Name>Service.cs` and its implementation. Inject the repository interface. Business rules go here.
5. **Controller** in `WEB-API/Controllers/`.
   - Inject the service interface.
   - Use `[Route("api/[controller]")]`, `[ApiController]` and the correct HTTP attribute.
   - Return `ActionResult<T>` or `IActionResult` with the correct status code, for example `CreatedAtAction` for a POST and `NotFound()` when the result is `null`.
6. **DI:** register every new interface and class pair in `WEB-API/Program.cs` with **`AddTransient`**:
   ```csharp
   builder.Services.AddTransient<IXRepository, XRepository>();
   builder.Services.AddTransient<IXService, XService>();
   ```
   Never create dependencies with `new`.

**Async/await:** any method that does I/O (database, files, HTTP) is `async Task`/`async Task<T>` and is awaited all the way up to the controller. Don't use `.Result`, `.Wait()` or `async void`. Pure in-memory logic stays synchronous.

## Step 4: Verify

- Run `dotnet build WEB-API.slnx` and fix any errors and new warnings.
- Give the user a summary of the endpoint: method, route, request and response DTOs, and status codes. Suggest a request they can add to `WEB-API/WEB-API.http` or try in Swagger.
