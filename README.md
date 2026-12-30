# Matgry Web API – Getting Started

This README is the first part of a practical, code-first guide to the Matgry ASP.NET Core Web API. The objective is to understand how the application starts, how its projects work together, and how an HTTP request reaches a real endpoint.

> **Learning path:** This document gets you from cloning the repository to calling the first Products endpoint. Deeper topics (DTOs, dependency injection, EF Core, repositories, AutoMapper, middleware, and authentication) will be documented separately under `docs/`.

## 1. What you will build and run

Matgry is organized into four main projects:

| Project | Responsibility |
|---|---|
| `Matgry.APIs` | HTTP entry point: controllers, middleware, API configuration, and application startup |
| `Matgary.Core` | Core entities, repository contracts, and shared DTO/parameter types |
| `Matgary.Repository` | Entity Framework Core DbContexts, entity configurations, migrations, seeding, and repository implementations |
| `Matgary.Service` | Application/business services, service interfaces, response DTOs, and mapping profiles |

The first endpoint we will call is:

- `GET /api/product` – retrieve products, with optional filtering, sorting, and pagination.
- `GET /api/product/{id}` – retrieve one product by its ID.

The actual controller is `Matgry.APIs/Controller/ProductController.cs`. Its base class, `ApiBaseController`, defines the common route `api/[controller]`. Because the controller class is named `ProductController`, the route becomes `api/product`.

## 2. Prerequisites

Install the following before running the repository:

1. **.NET SDK** – the project files target a specific .NET version. Check the `TargetFramework` in the `.csproj` files and install the matching SDK. You can see installed SDKs with:

   ```bash
   dotnet --list-sdks
   dotnet --info
   ```

2. **SQL Server** – the application configures SQL Server connections for the store database and the Identity database.
3. **IDE or editor** – Visual Studio, Visual Studio Code, or Rider.
4. **API client** – the project maps an OpenAPI document in Development. You can also use Postman or curl.

> **Configuration note:** The repository's startup code reads connection strings named `DefaultConnection` and `IdentityConnection`. Set both in your local configuration before running the API. Do not commit real passwords or production connection strings.

## 3. Clone the repository

Open a terminal and run:

```bash
git clone https://github.com/amfathy/Matgry.git
cd Matgry
```

Inspect the repository root:

```bash
dir
dotnet sln list
```

**Repository snapshot note:** the current `main` branch tree contains the C# source folders and files, but no tracked `.sln` or `.csproj` files were present when this guide was written. Therefore, the source code can be inspected, but the checkout as currently published may not be buildable with the `dotnet` CLI until the solution/project files are restored or added. If your local working copy contains these files (for example, they are untracked or available on another branch), use their actual paths.

## 4. Understand the startup project

The API startup code is in:

```text
Matgry.APIs/
  Program.cs
  Controller/
    ApiBaseController.cs
    ProductController.cs
  Middleware/
  Extensions/
  Errors/
```

Once the `.sln` and `.csproj` files are available, run the following from the repository root (replace the placeholder with the actual API project path):

```bash
dotnet restore <path-to-Matgry.APIs.csproj>
dotnet build <path-to-Matgry.APIs.csproj>
dotnet run --project <path-to-Matgry.APIs.csproj>
```

Do not copy the placeholder literally. At present, the published repository tree does not expose the API `.csproj`, so its target framework and exact project path cannot be confirmed from the tracked source files.

### What happens in Program.cs?

The current `Program.cs` follows the standard ASP.NET Core startup pattern:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register database contexts, repositories, services,
// AutoMapper, Identity, and API behavior configuration.

var app = builder.Build();

// Apply migrations and seed data in a service scope.

// Configure middleware and map controllers.
app.UseMiddleware<ExceptionMiddlware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

There are two important phases:

- **Build/configuration phase:** `builder.Services...` registers services in the dependency injection container. These registrations tell ASP.NET Core how to create the objects required by controllers and other components.
- **Request-processing phase:** after `builder.Build()`, middleware is configured and controller endpoints are mapped. `app.Run()` starts the web application.

The real repository's `Program.cs` also configures two DbContexts, Identity, generic and product repositories, the product service, AutoMapper, custom validation responses, database migrations, and seed data. We will explain these in dedicated documents rather than hiding them inside this first walkthrough.

## 5. Configure the databases

The startup code reads these connection-string keys:

- `DefaultConnection` – used by `StoreContext`.
- `IdentityConnection` – used by `AppIdentityDbContext`.

Add the corresponding values to your local configuration (for example, User Secrets or an untracked local settings file). A development-only example shape is:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your-store-sql-server-connection-string>",
    "IdentityConnection": "<your-identity-sql-server-connection-string>"
  }
}
```

Do not paste real credentials into this README or commit them to Git.

### Why must SQL Server be available?

During startup, the API creates a service scope, resolves both DbContexts, and calls:

```csharp
await dbContext.Database.MigrateAsync();
await IdentityDbContext.Database.MigrateAsync();
```

It then runs the Identity and store seed methods. Consequently, a database connection problem or a migration/seed failure can prevent the application from finishing startup. Make sure SQL Server is running and the connection strings point to reachable databases.

## 6. Run the API

From the repository root:

```bash
dotnet run --project <path-to-Matgry.APIs.csproj>
```

Read the terminal output. ASP.NET Core prints the listening address(es), for example `https://localhost:<port>` or `http://localhost:<port>`. Use the exact address printed by your application; do not assume a port.

In the Development environment, the source maps the OpenAPI document using `app.MapOpenApi()`. Open the OpenAPI endpoint using the route configured by the framework/project, or use the printed application URL with an API client. This repository does not currently show an explicit Swagger UI registration in the inspected startup code, so do not assume a Swagger UI page is available.

## 7. Understand the first endpoint

### 7.1 The shared controller base class

File: `Matgry.APIs/Controller/ApiBaseController.cs`

```csharp
[Route("api/[controller]")]
[ApiController]
public class ApiBaseController : ControllerBase
{
}
```

- `[Route("api/[controller]")]` defines a route template shared by controllers that inherit this base class. The `[controller]` token is replaced by the controller name without the `Controller` suffix.
- `[ApiController]` enables API-controller conventions such as automatic model-state validation behavior and binding-source inference.
- `ControllerBase` provides common behavior for HTTP APIs without the view-related features of MVC's `Controller`.

### 7.2 The Products controller

File: `Matgry.APIs/Controller/ProductController.cs`

The controller inherits `ApiBaseController`, so its base route is:

```text
/api/product
```

It receives `IProductService` through constructor injection:

```csharp
public class ProductController : ApiBaseController
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
}
```

This means the controller depends on the service interface, not on a concrete service implementation. The dependency injection registration in `Program.cs` maps `IProductService` to `ProductService`.

### 7.3 Endpoint A – get all products

The controller action is:

```csharp
[HttpGet]
public async Task<ActionResult<PaginationDto<ProductToReturnDto>>> GetProducts(
    [FromQuery] ProductParam productParam)
{
    var products = await _productService.GetProductsAsync(productParam);
    return Ok(products);
}
```

The HTTP request is:

```http
GET /api/product
```

Optional query parameters are bound to `ProductParam`. The implementation supports these filters/sorting inputs:

| Query parameter | Purpose |
|---|---|
| `Id` | Filter by product ID |
| `brandId` | Filter by brand ID |
| `typeId` | Filter by type ID |
| `sort` | Sort: `priceAsc`, `priceDesc`, `nameAsc`, or `nameDesc` |
| `PageIndex` | Requested page number; defaults to `1` and is clamped to a minimum of `1` |
| `PageSize` | Number of records per page; defaults to `10` and is clamped between `1` and `10` |

For example, after checking the parameter defaults and database contents in your local project, a request could look like:

```http
GET /api/product?brandId=1&typeId=2&sort=priceAsc&PageIndex=1&PageSize=10
```

The parameter names and defaults are based on `Matgary.Core/DTOs/ProductParam.cs`. Query-string binding is generally case-insensitive, but use the names shown in the DTO for consistency. The current implementation limits `PageSize` to a maximum of 10.

The action returns `Ok(products)`, which produces an HTTP `200 OK` response when the operation completes successfully.

### 7.4 Endpoint B – get one product by ID

The second action is:

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
{
    var product = await _productService.GetProductByIdAsync(id);

    if (product is null)
        return NotFound();

    return Ok(product);
}
```

Request:

```http
GET /api/product/1
```

- If the product exists, the API returns `200 OK` and the mapped product DTO.
- If it does not exist, the API returns `404 Not Found`.

## 8. Follow the request through the layers

For `GET /api/product/1`, the current implementation follows this path:

```text
HTTP Client
    |
    v
ASP.NET Core middleware pipeline
    |
    v
Controller routing
    |
    v
ProductController.GetProduct(id)
    |
    v
IProductService
    |
    v
ProductService.GetProductByIdAsync(id)
    |
    v
IProductRepository
    |
    v
ProductRepository.GetProductWithDetailsAsync(id)
    |
    v
StoreContext / Entity Framework Core
    |
    v
SQL Server
```

The service checks whether the entity was found and uses AutoMapper to convert the entity into `ProductToReturnDto`. The controller translates the result into an HTTP response.

This separation is useful because each layer has a focused responsibility:

- **Controller:** HTTP concerns (route, input binding, status codes).
- **Service:** application logic and mapping to a response model.
- **Repository:** data-access query.
- **DbContext:** EF Core representation of the database session and entity sets.

## 9. Test the endpoint

Use Postman, curl, or another HTTP client.

Example with curl (replace the port with the one printed by `dotnet run`):

```bash
curl -k "https://localhost:<port>/api/product"
curl -k "https://localhost:<port>/api/product/1"
```

The `-k` option tells curl to skip local development certificate validation. Use it only for local development; do not disable certificate validation in production.

For query parameters:

```bash
curl -k "https://localhost:<port>/api/product?brandId=1&sort=priceAsc&PageIndex=1&PageSize=10"
```

Check the following:

- The application starts without database or migration errors.
- The request reaches the Products controller.
- The response status is appropriate (`200` or `404` for the ID endpoint).
- The returned JSON matches the expected DTO/pagination shape.

## 10. Troubleshooting

| Symptom | What to check |
|---|---|
| `dotnet` command not found | Install the .NET SDK and reopen the terminal. |
| Build fails with target-framework errors | Install the SDK that matches the project's `TargetFramework`. |
| SQL connection error at startup | Check SQL Server availability and both connection strings. |
| Login/database permission error | Verify the SQL Server authentication mode and database permissions. |
| Migration fails | Check migration state, schema permissions, and whether the correct DbContext is being used. |
| API starts but request returns 404 | Check the URL, controller route, controller mapping, and endpoint path. |
| Product ID returns 404 | Verify that the product exists in the store database. |
| OpenAPI document is unavailable | Ensure the application is running in Development and inspect the OpenAPI route/configuration for the installed ASP.NET Core version. |

## 11. What we will document next

The README is the orientation and first-run guide. Each topic below will have its own focused explanation, with code from this repository, diagrams, examples, trade-offs, and common mistakes.

1. [ ] Project structure and responsibilities
2. [ ] Dependency Injection and service lifetimes
3. [ ] Controllers, routing, model binding, and HTTP responses
4. [ ] DTOs – why they exist and how request/response DTOs differ from entities
5. [ ] Entity Framework Core and DbContext
6. [ ] Repository pattern and generic repositories
7. [ ] Service layer and separation of concerns
8. [ ] AutoMapper and mapping profiles
9. [ ] Filtering, sorting, and pagination
10. [ ] Middleware and global exception handling
11. [ ] Validation and consistent API error responses
12. [ ] ASP.NET Core Identity and authentication

---

**Important:** This README explains the code paths found in the current repository source. Verify the local `.csproj` target framework, launch profile/ports, and connection-string values in your checkout before treating environment-specific commands or URLs as fixed.
