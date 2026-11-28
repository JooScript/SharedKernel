# SharedKernel

A reusable **.NET 10** Shared Kernel architected specifically to be **plugged into Clean Architecture solutions**. It encapsulates the foundational boilerplate across all layers—Domain models, Application abstractions & CRUD services, Infrastructure EF Core persistence & generic repositories, and API presentation middlewares & controllers—so new microservices and enterprise applications can be built rapidly on top of a consistent, robust, and tested foundation.

- **Repository:** https://github.com/JooScript/SharedKernel
- **Toolkit Dependency:** [CS_Utilities](https://github.com/JooScript/CS_Utilities)
- **Target Framework:** `net10.0`
- **Solution:** `SharedKernel.sln`

---

## Clean Architecture Integration

`SharedKernel` is designed following the **Clean Architecture (Onion Architecture)** dependency rule: **dependencies point strictly inward**. Each library project in `SharedKernel` mirrors the corresponding layer in a Clean Architecture project, allowing you to plug them directly into your solution layer by layer.

```mermaid
flowchart TB
    subgraph ConsumingApp["Your Clean Architecture Application"]
        subgraph ConsumingApi["Presentation / Web API Layer"]
            MyAppApi["Controllers, Program.cs, Middlewares"]
        end
        subgraph ConsumingInfra["Infrastructure Layer"]
            MyAppInfra["AppDbContext, Specific Repos, External Adapters"]
        end
        subgraph ConsumingAppLayer["Application Layer"]
            MyAppUseCases["Use Cases, Feature Services, DTOs, Mappings"]
        end
        subgraph ConsumingDomain["Domain Layer"]
            MyAppDomain["Entities, Aggregates, Domain Enums"]
        end
    end

    subgraph SK["SharedKernel (Plug-in Foundation)"]
        SKApi["SharedKernel.Api<br/>(Middlewares, ApiResponse, AuthController, TokenService)"]
        SKInfra["SharedKernel.Infra<br/>(SharedKernelDbContext, Generic Repos, UnitOfWork, Identity)"]
        SKApp["SharedKernel.App<br/>(Base Services, Repo/Auth Abstractions, Events, DTOs)"]
        SKDomain["SharedKernel.Domains<br/>(SharedKernelBaseTable, CurrentState, SaveResultType)"]
    end

    MyAppApi -->|"references"| SKApi
    MyAppInfra -->|"references"| SKInfra
    MyAppUseCases -->|"references"| SKApp
    MyAppDomain -->|"references"| SKDomain

    ConsumingApi --> ConsumingAppLayer
    ConsumingInfra --> ConsumingAppLayer
    ConsumingInfra --> ConsumingDomain
    ConsumingAppLayer --> ConsumingDomain

    SKApi --> SKApp
    SKInfra --> SKApp
    SKInfra --> SKDomain
    SKApp --> SKDomain
```

### Layer Mapping Matrix

| Clean Architecture Layer | Consuming Project References | SharedKernel Package / Project | What It Supplies |
| :--- | :--- | :--- | :--- |
| **Domain** | Core business entities | `SharedKernel.Domains` | `SharedKernelBaseTable` (audit + soft delete), `CurrentStateType`, `SaveResultType`, `ValidationResult`, logging and auth entities (`TbAuditLog`, `TbRefreshToken`, `TbUserSession`). **Zero dependencies.** |
| **Application** | Use cases & interfaces | `SharedKernel.App` | Generic CRUD service `SharedKernelBaseService<Tb, Dto>`, repo abstractions (`ISharedKernelTableCmdRepo`, `ISharedKernelTableQryRepo`, `ISharedKernelUnitOfWork`), auth contracts (`IToken`, `IUserCmd`, `IUserQry`, `IRefreshToken`), audit pub/sub events (`ICrudPublisher`, `IAuditLogSubscriber`), DTOs, validation attributes, and localized resources. |
| **Infrastructure** | Persistence & external tech | `SharedKernel.Infra` | `SharedKernelDbContext<TUser, TRole>` with automated EF Core conventions, generic repositories (`SharedKernelTableCmdRepo`, `SharedKernelTableQryRepo`, `SharedKernelViewRepo`), Unit of Work implementation, and ASP.NET Core Identity integration. |
| **API / Presentation**| Entry point & HTTP boundary | `SharedKernel.Api` | `AddSharedKernel()` DI extension, `SharedKernelAuthController` (full authentication flow), RFC 7807 `ErrorHandlingMiddleware`, `IdempotencyMiddleware`, `EventsSubscriptionMiddleware`, `ApiResponse<T>` envelope, and filters. |

---

## Project Structure

> Clean, git-tracked solution hierarchy (omitting build outputs such as `bin/`, `obj/`, IDE caches, and temporary files per `.gitignore`):

```
SharedKernel/
├── SharedKernel.sln
├── .gitignore
├── README.md
├── Src/
│   ├── Domains/                                # Enterprise Domain Core (No dependencies)
│   │   ├── Models/
│   │   │   ├── Base/
│   │   │   │   └── SharedKernelBaseTable.cs    # Id (Guid), CreatedAt/By, UpdatedAt/By, CurrentState
│   │   │   ├── Logging/
│   │   │   │   └── TbAuditLog.cs               # Audit log entity
│   │   │   ├── RefreshToken/
│   │   │   │   ├── TbRefreshToken.cs           # Refresh token with rotation support
│   │   │   │   └── TbUserSession.cs            # Session tracking (UserAgent, IP)
│   │   │   └── PageReuslt.cs
│   │   ├── Types/
│   │   │   ├── CurrentState.cs                 # CurrentStateType (Deleted = 0, Active = 1, InActive = 2)
│   │   │   ├── SaveResultType.cs               # Operation status & affected EntityId
│   │   │   ├── StrEnum.cs                      # String-based enum pattern
│   │   │   └── ValidationResult.cs
│   │   └── SharedKernel.Domains.csproj
│   │
│   ├── App/                                    # Application Use Cases & Abstractions
│   │   ├── Abstractions/
│   │   │   ├── Repos/                          # ISharedKernelQueryRepo, TableQry, TableCmd, View, UnitOfWork
│   │   │   └── Services/                       # IBaseService, ICmdBaseService, IQryBaseService, IMapper,
│   │   │                                       # IToken, IUserCmd, IUserQry, IRefreshToken, IEmailing,
│   │   │                                       # ICrudPublisher, IAuditLogSubscriber, IAuditLog
│   │   ├── Constants/                          # SystemRoles (Admin, User)
│   │   ├── Dtos/                               # Base DTOs, User/Auth DTOs, AuditLogDto, Validation attributes
│   │   ├── Enums/                              # DeleteType, SaveModeType, FilterMode, EntityEnums
│   │   ├── Events/                             # CrudPublisher, AuditLogSubscriber, CrudEventArgs
│   │   ├── Exceptions/                         # BusinessLogicException, MappingException, NotFoundException
│   │   ├── Models/                             # JwtSettings, EmailSettings, PagedQuery
│   │   ├── Resources/                          # ResActions, ResLabels, ResMessages (.resx localization)
│   │   ├── Services/                           # SharedKernelBaseService (generic CRUD), BlHelper,
│   │   │                                       # RefreshTokenService, AuditLogService, EmailingService
│   │   └── SharedKernel.App.csproj
│   │
│   ├── Infra/                                  # Persistence & External Infrastructure
│   │   ├── Config/                             # EF Core entity configurations (AuditLog, RefreshToken, UserSession)
│   │   ├── Context/                            # SharedKernelDbContext<TUser, TRole> (IdentityDbContext + conventions)
│   │   ├── Exceptions/                         # DataAccessException
│   │   ├── Identity/                           # SharedKernelAppUser, SharedKernelAppRole
│   │   ├── Repos/                              # SharedKernelQueryRepo, TableQryRepo, TableCmdRepo, ViewRepo, UnitOfWork
│   │   └── SharedKernel.Infra.csproj
│   │
│   └── Api/                                    # Presentation & Web API Infrastructure
│       ├── Constants/                          # HeadersConsts, RateLimitingPlices
│       ├── Controllers/Auth/                   # SharedKernelAuthController (register, login, refresh, 2FA, password)
│       ├── Exceptions/                         # ApiException
│       ├── Extentions/                         # ServiceCollectionExtensions (AddSharedKernel)
│       ├── Filters/                            # TrimStringsFilter
│       ├── Middlewares/                        # ErrorHandlingMiddleware (RFC 7807), IdempotencyMiddleware, EventsSubscriptionMiddleware
│       ├── Models/                             # ApiResponse<T>, HeaderPagination
│       ├── Services/                           # TokenService (JWT), BaseUserCmdService, BaseUserQryService, UserSessionService
│       └── SharedKernel.Api.csproj
│
└── Test/
    ├── Domains/                                # SharedKernel.Domains.Test (Domain models & value types)
    ├── App/                                    # SharedKernel.App.Test (Application services, events, validators)
    ├── Infra/                                  # SharedKernel.Infra.Test (EF Core InMemory repos & Unit of Work)
    └── Api/                                    # SharedKernel.Api.Tests (Controllers, middlewares, filters, DI)
```

---

## Step-by-Step Example: Plugging Into a Clean Architecture Project

Here is a practical, end-to-end walkthrough showing how an application (e.g. an e-commerce catalog with a `Product` entity) plugs `SharedKernel` into each of its Clean Architecture layers.

```
MySolution/
├── MySolution.Domain/          --> references SharedKernel.Domains
├── MySolution.Application/     --> references SharedKernel.App (& MySolution.Domain)
├── MySolution.Infrastructure/  --> references SharedKernel.Infra (& MySolution.Application)
└── MySolution.Api/             --> references SharedKernel.Api (& MySolution.Infrastructure)
```

### 1. Domain Layer (`MySolution.Domain`)

Inherit your domain entities from `SharedKernelBaseTable`. This automatically equips your entity with GUID primary key `Id`, audit tracking (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`), and lifecycle management via `CurrentState`.

```csharp
using SharedKernel.Domains.Models.Base;

namespace MySolution.Domain.Entities;

public class Product : SharedKernelBaseTable
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
```

---

### 2. Application Layer (`MySolution.Application`)

Define your Data Transfer Object (DTO) and derive your feature service from `SharedKernelBaseService<Tb, Dto>`. This instantly provides complete asynchronous CRUD capabilities (`GetAllAsync`, `GetByIdAsync`, `CountAsync`, `IsExistsAsync`, `AddAsync`, `UpdateAsync`, `ChangeStatusAsync`, `SoftDeleteAsync`, `HardDeleteAsync`) with audit normalization.

```csharp
// DTO definition
using SharedKernel.App.Dtos.Base;

namespace MySolution.Application.Dtos;

public class ProductDto : SharedKernelBaseDto
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
```

```csharp
// Feature service implementation
using MySolution.Application.Dtos;
using MySolution.Domain.Entities;
using SharedKernel.App.Abstractions.Repos;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.App.Services.Base;

namespace MySolution.Application.Services;

public interface IProductService : SharedKernel.App.Abstractions.Services.Base.IBaseService<Product, ProductDto>
{
}

public class ProductService(
    ISharedKernelTableCmdRepo<Product> cmdRepo,
    ISharedKernelTableQryRepo<Product> qryRepo,
    IUserQry userQry)
    : SharedKernelBaseService<Product, ProductDto>(cmdRepo, qryRepo, userQry), IProductService
{
    public override ProductDto ToDto(Product entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Sku = entity.Sku,
        Price = entity.Price,
        StockQuantity = entity.StockQuantity,
        CurrentState = entity.CurrentState
    };

    public override Product ToEntity(ProductDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Sku = dto.Sku,
        Price = dto.Price,
        StockQuantity = dto.StockQuantity
    };
}
```

---

### 3. Infrastructure Layer (`MySolution.Infrastructure`)

Extend `SharedKernelDbContext<AppUser, AppRole>`. The base context automatically configures string length defaults (100 characters max), primary keys, foreign keys pointing to identity users with `DeleteBehavior.Restrict`, and immutable `CreatedAt` and `CreatedBy` fields via `PropertySaveBehavior.Ignore`.

```csharp
using Microsoft.EntityFrameworkCore;
using MySolution.Domain.Entities;
using SharedKernel.Infra.Context;
using SharedKernel.Infra.Identity;

namespace MySolution.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : SharedKernelDbContext<SharedKernelAppUser, SharedKernelAppRole>(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Applies SharedKernel global conventions and configurations

        builder.Entity<Product>(b =>
        {
            b.Property(p => p.Price).HasPrecision(18, 2);
            b.Property(p => p.Sku).HasMaxLength(50);
        });
    }
}
```

---

### 4. API / Presentation Layer (`MySolution.Api`)

In your ASP.NET Core `Program.cs`, plug in `AddSharedKernel()`, register your `DbContext`, wire repositories, and activate the SharedKernel middlewares.

#### Registering Services (`Program.cs`)

```csharp
using Microsoft.EntityFrameworkCore;
using MySolution.Application.Services;
using MySolution.Domain.Entities;
using MySolution.Infrastructure.Data;
using SharedKernel.Api.Extentions;
using SharedKernel.Api.Middlewares;
using SharedKernel.App.Abstractions.Repos;
using SharedKernel.Infra.Identity;
using SharedKernel.Infra.Repos;

var builder = WebApplication.CreateBuilder(args);

// 1. Plug in SharedKernel foundational services
builder.Services.AddSharedKernel();

// 2. Configure Database Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Register Identity
builder.Services.AddIdentityCore<SharedKernelAppUser>()
    .AddRoles<SharedKernelAppRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// 4. Register SharedKernel Repositories for your entities
builder.Services.AddScoped<ISharedKernelTableCmdRepo<Product>, SharedKernelTableCmdRepo<Product, AppDbContext>>();
builder.Services.AddScoped<ISharedKernelTableQryRepo<Product>, SharedKernelTableQryRepo<Product, AppDbContext>>();
builder.Services.AddScoped<ISharedKernelUnitOfWork, SharedKernelUnitOfWork<AppDbContext>>();

// 5. Register Feature Services
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddControllers();

var app = builder.Build();

// 6. Plug in SharedKernel Middlewares
app.UseMiddleware<ErrorHandlingMiddleware>();        // Standardizes unhandled exceptions into RFC 7807 ProblemDetails
app.UseMiddleware<IdempotencyMiddleware>();          // Replays cached response on duplicate Idempotency-Key
app.UseMiddleware<EventsSubscriptionMiddleware>();    // Auto-wires audit logger to CRUD events

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

#### Consuming Controller (`ProductsController.cs`)

Wrap responses with `ApiResponse<T>` for consistent API output:

```csharp
using Microsoft.AspNetCore.Mvc;
using MySolution.Application.Dtos;
using MySolution.Application.Services;
using SharedKernel.Api.Models;

namespace MySolution.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProductDto>>>> GetAll(CancellationToken ct)
    {
        var products = await productService.GetAllAsync(ct);
        return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(products));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(Guid id, CancellationToken ct)
    {
        var product = await productService.GetByIdAsync(id, ct);
        if (product is null)
            return NotFound(ApiResponse<ProductDto>.FailResponse("Product not found"));

        return Ok(ApiResponse<ProductDto>.SuccessResponse(product));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] ProductDto dto, CancellationToken ct)
    {
        var result = await productService.AddAsync(dto, ct);
        if (result.IsSaved)
            return Ok(ApiResponse<string>.SuccessResponse("Product created successfully", result.EntityId.ToString()));

        return BadRequest(ApiResponse<string>.FailResponse("Failed to create product"));
    }
}
```

---

## Linking SharedKernel in a Solution (Real-World Example: Sanad-api)

In real-world enterprise architectures like [Sanad-api](file:///d:/Joe/GitHub/Sanad/Sanad-api), `SharedKernel` is linked directly as source projects across Clean Architecture layers rather than as separate pre-compiled binary packages. This provides full debugging transparency, seamless cross-project refactoring, and instant updates across your microservices.

Here is the exact step-by-step workflow used in `Sanad-api` (`D:\Joe\GitHub\Sanad\Sanad-api`) to link `SharedKernel` and its toolkit dependency:

### 1. Workspace Directory Structure

Maintain a clean sibling folder layout on disk:

```
GitHub/
├── SharedKernel/                         # https://github.com/JooScript/SharedKernel
│   ├── SharedKernel.sln
│   ├── Src/
│   │   ├── Domains/SharedKernel.Domains.csproj
│   │   ├── App/SharedKernel.App.csproj
│   │   ├── Infra/SharedKernel.Infra.csproj
│   │   └── Api/SharedKernel.Api.csproj
│   └── Test/
│       ├── Domains/SharedKernel.Domains.Test.csproj
│       ├── App/SharedKernel.App.Test.csproj
│       ├── Infra/SharedKernel.Infra.Test.csproj
│       └── Api/SharedKernel.Api.Tests.csproj
│
├── ToolKits/
│   └── CS_Utils/                         # Toolkit: https://github.com/JooScript/CS_Utilities
│       ├── Src/Utils.csproj
│       └── Test/Utils.Test.csproj
│
└── Sanad/
    └── Sanad-api/                        # Consumer Application
        ├── Sanad.sln
        ├── Src/
        │   ├── Domains/Sanad.Domains.csproj
        │   ├── App/Sanad.App.csproj
        │   ├── Infra/Sanad.Infra.csproj
        │   └── Api/Sanad.Api.csproj
        └── Test/
            ├── Domains/Sanad.Domains.Test.csproj
            └── Api/Sanad.Api.Test.csproj
```

### 2. Clone Repositories

Clone both the Shared Kernel and its foundational toolkit [CS_Utilities](https://github.com/JooScript/CS_Utilities) into your workspace:

```bash
# Clone Toolkit into ToolKits/CS_Utils
git clone https://github.com/JooScript/CS_Utilities.git ToolKits/CS_Utils

# Clone SharedKernel
git clone https://github.com/JooScript/SharedKernel.git SharedKernel
```

> [!NOTE]
> `SharedKernel.App` and `SharedKernel.Infra` rely on the **CS_Utilities** toolkit (`https://github.com/JooScript/CS_Utilities`) at `..\..\..\ToolKits\CS_Utils\Src\Utils.csproj` for core utility functions and cross-cutting helpers.

### 3. Add SharedKernel to Your Solution File (`Sanad.sln`)

Add `SharedKernel` projects into a dedicated solution folder so they are grouped cleanly in Visual Studio / Rider:

```bash
cd Sanad/Sanad-api

# Add Core SharedKernel projects into the "SharedKernel" solution folder
dotnet sln Sanad.sln add ../../SharedKernel/Src/Domains/SharedKernel.Domains.csproj --solution-folder "SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Src/App/SharedKernel.App.csproj --solution-folder "SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Src/Infra/SharedKernel.Infra.csproj --solution-folder "SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Src/Api/SharedKernel.Api.csproj --solution-folder "SharedKernel"

# (Optional) Add SharedKernel Test projects into "Test/SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Test/Domains/SharedKernel.Domains.Test.csproj --solution-folder "Test/SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Test/App/SharedKernel.App.Test.csproj --solution-folder "Test/SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Test/Infra/SharedKernel.Infra.Test.csproj --solution-folder "Test/SharedKernel"
dotnet sln Sanad.sln add ../../SharedKernel/Test/Api/SharedKernel.Api.Tests.csproj --solution-folder "Test/SharedKernel"
```

### 4. Link Layer-by-Layer Project References (`.csproj`)

In Clean Architecture, each layer in your consumer project references only its matching layer in `SharedKernel`:

#### A. Domain Layer (`Sanad.Domains.csproj`)
```bash
dotnet add Src/Domains/Sanad.Domains.csproj reference ../../../../SharedKernel/Src/Domains/SharedKernel.Domains.csproj
```
Or directly in `Src/Domains/Sanad.Domains.csproj`:
```xml
<ItemGroup>
    <ProjectReference Include="..\..\..\..\SharedKernel\Src\Domains\SharedKernel.Domains.csproj" />
</ItemGroup>
```

#### B. Application Layer (`Sanad.App.csproj`)
```bash
dotnet add Src/App/Sanad.App.csproj reference ../../../../SharedKernel/Src/App/SharedKernel.App.csproj
```
Or directly in `Src/App/Sanad.App.csproj`:
```xml
<ItemGroup>
    <ProjectReference Include="..\..\..\..\SharedKernel\Src\App\SharedKernel.App.csproj" />
    <ProjectReference Include="..\Domains\Sanad.Domains.csproj" />
</ItemGroup>
```

#### C. Infrastructure Layer (`Sanad.Infra.csproj`)
```bash
dotnet add Src/Infra/Sanad.Infra.csproj reference ../../../../SharedKernel/Src/Infra/SharedKernel.Infra.csproj
```
Or directly in `Src/Infra/Sanad.Infra.csproj`:
```xml
<ItemGroup>
    <ProjectReference Include="..\..\..\..\SharedKernel\Src\Infra\SharedKernel.Infra.csproj" />
    <ProjectReference Include="..\App\Sanad.App.csproj" />
    <ProjectReference Include="..\Domains\Sanad.Domains.csproj" />
</ItemGroup>
```

#### D. Presentation / Web API Layer (`Sanad.Api.csproj`)
```bash
dotnet add Src/Api/Sanad.Api.csproj reference ../../../../SharedKernel/Src/Api/SharedKernel.Api.csproj
```
Or directly in `Src/Api/Sanad.Api.csproj`:
```xml
<ItemGroup>
    <ProjectReference Include="..\..\..\..\SharedKernel\Src\Api\SharedKernel.Api.csproj" />
    <ProjectReference Include="..\App\Sanad.App.csproj" />
    <ProjectReference Include="..\Infra\Sanad.Infra.csproj" />
</ItemGroup>
```

---

### 5. Consumption Patterns in Code (from Sanad-api)

#### Domain Base Table (`Sanad.Domains`)
Define an abstract base table inheriting from `SharedKernelBaseTable` so all business entities inherit audit fields, primary keys, and state tracking:
```csharp
using SharedKernel.Domains.Models.Base;

namespace Sanad.Domains.Models.Base;

public abstract class BaseTable : SharedKernelBaseTable
{
}
```

#### Database Context (`Sanad.Infra`)
Derive your application DbContext from `SharedKernelDbContext<TUser, TRole>`:
```csharp
using Microsoft.EntityFrameworkCore;
using Sanad.Domains.Models.Identity;
using SharedKernel.Infra.Context;

namespace Sanad.Infra.Context;

public partial class SanadDbContext : SharedKernelDbContext<TbUser, TbRole>
{
    public SanadDbContext(DbContextOptions<SanadDbContext> options) : base(options) { }
}
```

#### Full Auth Controller Inheritance (`Sanad.Api`)
Inherit directly from `SharedKernelAuthController` to gain out-of-the-box endpoints for registration, login, logout, refresh tokens, email confirmation, password resets, and 2FA:
```csharp
using Microsoft.Extensions.Logging;
using SharedKernel.Api.Controllers.Auth;
using SharedKernel.App.Abstractions.Services.Auth;

namespace Sanad.Api.Controllers.Auth;

public class AuthController(
    IToken tokenService,
    IUserQry userQryService,
    IUserCmd userCmdService,
    IRefreshToken refreshTokenService,
    ILogger<AuthController> logger)
    : SharedKernelAuthController(tokenService, userQryService, userCmdService, refreshTokenService, logger);
```

---

## Configuration (`appsettings.json`)

Configure JWT settings and Email settings to power authentication, refresh token rotation, and emailing:

```json
{
  "Jwt": {
    "Issuer": "MyCleanApp",
    "Audience": "MyCleanAppUsers",
    "Key": "your-ultra-secure-key-with-at-least-32-characters-length",
    "ExpireMinutes": 15
  },
  "Email": {
    "SenderEmail": "notifications@mycleanapp.com",
    "Password": "secure-app-password",
    "SenderName": "My Clean Application"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyCleanDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

## Key Features & Conventions

- **Clean Architecture Purity**: `SharedKernel.Domains` is free of external framework dependencies.
- **Audit Trails**: Base tables enforce `CreatedAt`, `CreatedBy`, `UpdatedAt`, and `UpdatedBy`. `CreatedAt` and `CreatedBy` cannot be overwritten after creation.
- **Soft & Hard Delete**: Managed via `CurrentStateType` (`Deleted = 0`, `Active = 1`, `InActive = 2`).
- **Complete Auth Subsystem**: `SharedKernelAuthController` includes admin creation, user registration, login, logout, email confirmation, password reset, 2FA flag, and secure refresh token rotation stored in HTTP-only cookies.
- **Standardized API Envelope**: All endpoints return `ApiResponse<T>` with standard success/fail flags and message lists.
- **Resilient Pipeline**:
  - `ErrorHandlingMiddleware`: Translates domain and system exceptions into RFC 7807 ProblemDetails.
  - `IdempotencyMiddleware`: Transparently handles retries using the `Idempotency-Key` HTTP header.
  - `EventsSubscriptionMiddleware`: Connects `IAuditLogSubscriber` with `ICrudPublisher` during request execution.

---

## Prerequisites & Building

- **SDK:** .NET 10.0+
- **IDE:** Visual Studio 2022 / 2026, VS Code, or JetBrains Rider
- **Dependencies:** Sibling toolkit [CS_Utilities](https://github.com/JooScript/CS_Utilities) (`..\ToolKits\CS_Utils\Src\Utils.csproj`)

```bash
# Clone the Toolkit and SharedKernel into sibling folders
git clone https://github.com/JooScript/CS_Utilities.git ToolKits/CS_Utils
git clone https://github.com/JooScript/SharedKernel.git SharedKernel

cd SharedKernel

# Build the solution
dotnet build SharedKernel.sln

# Run test projects
dotnet test Test/Domains/SharedKernel.Domains.Test.csproj
dotnet test Test/App/SharedKernel.App.Test.csproj
dotnet test Test/Infra/SharedKernel.Infra.Test.csproj
dotnet test Test/Api/SharedKernel.Api.Tests.csproj
```
