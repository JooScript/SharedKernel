# Clean Code Architecture — SharedKernel (in diagrams)

A visual map of `SharedKernel.sln`: how the layers are stacked, which way dependencies point, how an HTTP request and a CRUD command travel through the code, and where the clean-code conventions are enforced.

> All diagrams are [Mermaid](https://mermaid.js.org/) and render directly on GitHub, in VS Code (Markdown Preview Mermaid Support), and in most modern Markdown viewers.

---

## Contents

1. [The dependency rule (onion view)](#1-the-dependency-rule-onion-view)
2. [Solution dependency graph](#2-solution-dependency-graph)
3. [What lives in each layer](#3-what-lives-in-each-layer)
4. [HTTP request pipeline](#4-http-request-pipeline)
5. [CRUD command flow](#5-crud-command-flow)
6. [Event-driven audit logging](#6-event-driven-audit-logging)
7. [Authentication and refresh-token rotation](#7-authentication-and-refresh-token-rotation)
8. [Domain model map](#8-domain-model-map)
9. [Repository and Unit-of-Work contracts](#9-repository-and-unit-of-work-contracts)
10. [Testing map](#10-testing-map)
11. [Clean-code conventions](#11-clean-code-conventions)
12. [Where the design bends the strict rule](#12-where-the-design-bends-the-strict-rule)
13. [Adding a feature — the intended path](#13-adding-a-feature--the-intended-path)

---

## 1. The dependency rule (onion view)

The classic Clean Architecture circles, mapped onto the four source projects. **Source code may only reference inward** — the domain knows nothing about EF Core, ASP.NET Core, or any service on top of it.

```mermaid
flowchart TB
    subgraph L4["4 - Frameworks and Drivers : SharedKernel.Api"]
        direction LR
        A1["Controllers<br/>AuthController"]
        A2["Middlewares<br/>ErrorHandling / Idempotency / EventsSubscription"]
        A3["DI composition root<br/>AddSharedKernel()"]
    end

    subgraph L3["3 - Application / Interface Adapters : SharedKernel.Bl"]
        direction LR
        B1["Use-case services<br/>SharedKernelBaseService"]
        B2["DTOs + validation attributes"]
        B3["Ports (contracts)<br/>IUserCmd / IUserQry / IToken / ICrudPublisher"]
    end

    subgraph L2["2 - Persistence / Infrastructure : SharedKernel.Da"]
        direction LR
        C1["Repositories + Unit of Work"]
        C2["SharedKernelDbContext"]
        C3["Identity + EF Core configurations"]
    end

    subgraph L1["1 - Enterprise / Domain : SharedKernel.Domains"]
        direction LR
        D1["SharedKernelBaseTable"]
        D2["Value types<br/>CurrentStateType / StrEnum / SaveResultType"]
        D3["Entities<br/>TbAuditLog / TbRefreshToken / TbUserSession"]
    end

    L4 -->|"references"| L3
    L3 -->|"references"| L2
    L2 -->|"references"| L1
```

**Reading the diagram**

| Circle | Project | Allowed to depend on |
| --- | --- | --- |
| 4 (outer) | `SharedKernel.Api` | `Bl` and the ASP.NET Core framework |
| 3 | `SharedKernel.Bl` | `Da`, `Domains` and small framework packages |
| 2 | `SharedKernel.Da` | `Domains`, EF Core and the `CS_Utils` toolkit |
| 1 (core) | `SharedKernel.Domains` | **nothing** — no package references at all |

---

## 2. Solution dependency graph

What the `.csproj` files actually declare. Solid arrows are `ProjectReference`s; dashed arrows are framework/package dependencies or test references.

```mermaid
flowchart LR
    Consumer["Consuming ASP.NET Core app"]

    subgraph Src["Src"]
        Api["SharedKernel.Api"]
        Bl["SharedKernel.Bl"]
        Da["SharedKernel.Da"]
        Dom["SharedKernel.Domains"]
    end

    subgraph External["External / sibling projects"]
        Utils["ToolKits/CS_Utils"]
        Zatca["ToolKits/ZatcaKit<br/>(in .sln, not referenced by Src)"]
        EF["EF Core 9 + ASP.NET Identity"]
        AspNet["Microsoft.AspNetCore.App<br/>(FrameworkReference)"]
        Pkg["FluentValidation 12 + LinqKit"]
    end

    subgraph Tests["Test"]
        TApi["Api.Tests"]
        TBl["Bl.Test"]
        TDa["Da.Test"]
        TDom["Domains.Test"]
    end

    Consumer --> Api
    Api --> Bl
    Api -.-> AspNet
    Bl --> Da
    Bl --> Dom
    Bl -.-> Pkg
    Da --> Dom
    Da --> Utils
    Da -.-> EF

    TApi -.-> Api
    TBl -.-> Bl
    TDa -.-> Da
    TDa -.-> Dom
    TDom -.-> Dom
```

Key facts from the project files:

- The reference chain is strictly **Api → Bl → Da → Domains** (Bl also references Domains directly).
- `Domains` has **zero** dependencies — it is the true core.
- `Da` owns EF Core 9, Identity, BCrypt and the sibling `CS_Utils` project.
- `Api` uses a `FrameworkReference` to `Microsoft.AspNetCore.App` instead of individual ASP.NET packages.
- `ZatcaKit` is listed in `SharedKernel.sln` but no source project currently references it.
- Every test project points at exactly one source layer (plus `Da.Test` → `Domains`).

---

## 3. What lives in each layer

```mermaid
flowchart TB
    subgraph API["SharedKernel.Api - HTTP boundary"]
        direction LR
        A1["Controllers/Auth<br/>register - login - logout - 2FA<br/>email confirmation - password reset - token refresh"]
        A2["Middlewares<br/>ErrorHandling (RFC 7807)<br/>Idempotency (Idempotency-Key)<br/>EventsSubscription"]
        A3["Services<br/>TokenService (JWT)<br/>BaseUserCmdService / BaseUserQryService<br/>UserSessionService"]
        A4["Models & filters<br/>ApiResponse(T) - HeaderPagination<br/>TrimStringsFilter"]
    end

    subgraph BL["SharedKernel.Bl - use cases"]
        direction LR
        B1["Services<br/>SharedKernelBaseService (generic CRUD)<br/>RefreshTokenService - AuditLogService - EmailingService"]
        B2["Contracts<br/>IBaseService / IQryBaseService / ICmdBaseService<br/>IUserCmd / IUserQry / IToken / IEmailing"]
        B3["Events<br/>CrudPublisher + event args<br/>AuditLogSubscriber"]
        B4["Support<br/>DTOs - validators - resources<br/>models (JwtSettings, PagedQuery) - exceptions"]
    end

    subgraph DA["SharedKernel.Da - persistence"]
        direction LR
        C1["DbContext<br/>SharedKernelDbContext(TUser,TRole)<br/>global conventions + base-table config"]
        C2["Repositories<br/>Query / TableQry / TableCmd / View<br/>UnitOfWork"]
        C3["Identity<br/>SharedKernelAppUser<br/>SharedKernelAppRole"]
        C4["EF configurations<br/>AuditLog - RefreshToken - UserSession"]
    end

    subgraph DOM["SharedKernel.Domains - core"]
        direction LR
        D1["Base entity<br/>SharedKernelBaseTable"]
        D2["Types<br/>CurrentStateType - SaveResultType<br/>ValidationResult - StrEnum"]
        D3["Entities<br/>TbAuditLog - TbRefreshToken<br/>TbUserSession"]
    end

    API --> BL
    BL --> DA
    DA --> DOM
```

---

## 4. HTTP request pipeline

`AddSharedKernel()` registers the services as **Scoped** (repositories, use-case services, token services, event publisher), while `ErrorHandlingMiddleware` is Transient. The composition root lives in the API layer, which is the only layer allowed to know concrete implementations.

```mermaid
sequenceDiagram
    autonumber
    participant Client
    participant EH as ErrorHandlingMiddleware
    participant IDEM as IdempotencyMiddleware
    participant FILTER as TrimStringsFilter
    participant CTRL as AuthController
    participant SVC as User / Token service
    participant REPO as Repository + UoW
    participant DB as DbContext / Database

    Client->>EH: HTTP request
    EH->>IDEM: next(context)
    Note over IDEM: cache hit on Idempotency-Key<br/> replays cached response
    IDEM->>FILTER: next(context)
    Note over FILTER: trims incoming string values
    FILTER->>CTRL: action dispatch
    CTRL->>CTRL: ModelState validation
    CTRL->>SVC: command / query (CancellationToken)
    SVC->>REPO: async repository call
    REPO->>DB: EF Core query or SaveChangesAsync
    DB-->>REPO: entity / result
    REPO-->>SVC: entity / result
    SVC-->>CTRL: DTO / UserResultDto / LogInResultDto
    CTRL-->>Client: ApiResponse(T) - 200 / 400 / 401
    Note over EH: unhandled exception is translated<br/>into RFC 7807 ProblemDetails
```

`EventsSubscriptionMiddleware` hooks `IAuditLogSubscriber` up to `ICrudPublisher` while a request flows through the pipeline; it is shown in detail in section 6.

---

## 5. CRUD command flow

`SharedKernelBaseService<Tb, Dto, TDbContext>` is the reusable use-case implementation. A feature service only supplies `ToDto` and `ToEntity` (and optionally overrides the `Can*` hooks).

```mermaid
sequenceDiagram
    autonumber
    participant CTRL as Feature controller
    participant BS as SharedKernelBaseService
    participant MAP as ToEntity / ToDto override
    participant HELPER as BlHelper
    participant REPO as ISharedKernelTableCmdRepo
    participant UOW as ISharedKernelUnitOfWork
    participant DB as SharedKernelDbContext

    CTRL->>BS: AddAsync(dto, ct)
    BS->>MAP: ToEntity(dto)
    MAP-->>BS: entity
    BS->>HELPER: NormalizeDbObjToAdd(entity, userId)
    Note over HELPER: sets CreatedAt / CreatedBy<br/>and initial CurrentState
    HELPER-->>BS: normalized entity
    BS->>REPO: AddAsync(entity, ct)
    REPO->>DB: DbSet.Add + SaveChangesAsync
    DB-->>REPO: SaveResultType
    REPO-->>BS: SaveResultType
    BS-->>CTRL: SaveResultType / BusinessLogicException
```

The query side is symmetrical: `GetAllAsync`, `GetByIdAsync`, `CountAsync`, `IsExistsAsync` go through `ISharedKernelTableQryRepo` and are projected to DTOs with `ToDto`. Status changes (`Activate`, `Deactivate`, `Delete` with `SoftDelete` / `HardDelete`) all funnel through `ChangeStatusAsync` or `cmdRepo.HardDeleteAsync`.

---

## 6. Event-driven audit logging

The publisher/subscriber pair is defined in `Bl.Contracts`, implemented in `Bl.Events`, composed in `Api`, and persisted through `Bl` → `Da`.

```mermaid
classDiagram
    class ICrudPublisher {
        <<interface>>
        +event Created
        +event Updated
        +event StatusChanged
        +Publish(args)
    }
    class CrudPublisher {
        +OnCreated(e)
        +OnUpdated(e)
        +OnStatusChanged(e)
    }
    class CrudEventArgs {
        <<abstract>>
        +Entity
        +Operation
    }
    class EntityCreatedEventArgs
    class EntityUpdatedEventArgs {
        +OriginalEntity
    }
    class EntityStatusChangedEventArgs {
        +PreviousState
        +NewState
    }
    class IAuditLogSubscriber {
        <<interface>>
        +Subscribe(publisher)
        +UnSubscribe(publisher)
    }
    class AuditLogSubscriber {
        -IAuditLog auditLog
        -Handle(args)
    }
    class IAuditLog {
        <<interface>>
        +AddAsync(dto, ct)
    }
    class AuditLogService

    ICrudPublisher <|.. CrudPublisher
    ICrudPublisher ..> CrudEventArgs : publishes
    CrudEventArgs <|-- EntityCreatedEventArgs
    CrudEventArgs <|-- EntityUpdatedEventArgs
    CrudEventArgs <|-- EntityStatusChangedEventArgs
    IAuditLogSubscriber <|.. AuditLogSubscriber
    IAuditLogSubscriber ..> ICrudPublisher : subscribes to
    IAuditLog <|.. AuditLogService
    AuditLogSubscriber --> IAuditLog : writes AuditLogDto
```

```mermaid
sequenceDiagram
    autonumber
    participant MW as EventsSubscriptionMiddleware
    participant PUB as CrudPublisher
    participant SUB as AuditLogSubscriber
    participant AUD as AuditLogService
    participant DB as TbAuditLog

    MW->>SUB: Subscribe(publisher)
    SUB->>PUB: Created += Handle, Updated += Handle, StatusChanged += Handle
    Note over PUB: A feature service calls Publish(args)
    PUB->>SUB: invoke Handle(args)
    SUB->>SUB: build AuditLogDto (action, entity, details)
    SUB->>AUD: AddAsync(dto, CancellationToken.None)
    AUD->>DB: persist audit record
    MW->>PUB: UnSubscribe on completion (when wired by caller)
```

> **Implementation note:** the publisher, subscriber and DI wiring exist today; the shipped library services do not yet call `Publish(...)`. Feature services can opt in by injecting `ICrudPublisher` and publishing the appropriate `CrudEventArgs`.

---

## 7. Authentication and refresh-token rotation

Two layers cooperate here: `Api` implements the user/token ports declared in `Bl`, and `Bl.RefreshTokenService` persists and rotates refresh tokens via `Da` repositories.

```mermaid
sequenceDiagram
    autonumber
    participant Client
    participant Auth as AuthController
    participant Cmd as BaseUserCmdService
    participant Token as TokenService
    participant RT as RefreshTokenService
    participant Session as UserSessionService
    participant IdP as ASP.NET Identity
    participant DB as DbContext

    rect rgb(235, 245, 255)
    Note over Client,DB: Login
    Client->>Auth: POST api/v1/auth/login
    Auth->>Cmd: LogInAsync(dto, ct)
    Cmd->>IdP: CheckPasswordSignIn / claims
    Cmd->>Token: GenerateAccessToken(claims)
    Cmd->>Session: track user agent + IP
    Cmd->>RT: GenerateRefreshToken(userId, sessionId)
    RT->>DB: persist TbRefreshToken
    Cmd-->>Auth: LogInResultDto (JWT + refresh token)
    Auth-->>Client: ApiResponse - JWT + refresh/CSRF cookies
    end

    rect rgb(240, 255, 240)
    Note over Client,DB: Refresh (rotation)
    Client->>Auth: POST api/v1/auth/refresh-token + cookies
    Auth->>RT: RefreshAsync(RefreshTokenDto, ct)
    RT->>DB: look up TbRefreshToken by value
    RT->>DB: deactivate old token
    RT->>DB: insert new token (rotation)
    RT-->>Auth: SaveResultType
    Auth->>Token: GenerateAccessToken(new claims)
    Auth-->>Client: new JWT + rotated cookies
    end

    rect rgb(255, 245, 235)
    Note over Client,DB: Logout
    Client->>Auth: POST api/v1/auth/logout
    Auth->>Cmd: LogoutAsync()
    Cmd->>RT: deactivate refresh token
    Cmd->>Session: close session
    Auth-->>Client: 200 ApiResponse
    end
```

Token characteristics (from `README.md` / `JwtSettings`): access tokens are short-lived (~5 minutes), refresh tokens live ~7 days and are stored server-side so they can be revoked and rotated.

---

## 8. Domain model map

The core is deliberately small and framework-free: one base entity, a handful of value types, and three shared entities.

```mermaid
classDiagram
    class SharedKernelBaseTable {
        +Guid Id
        +CurrentStateType CurrentState
        +DateTime CreatedAt
        +Guid CreatedBy
        +DateTime UpdatedAt
        +Guid UpdatedBy
    }
    class CurrentStateType {
        <<enumeration>>
        Deleted = 0
        Active = 1
        InActive = 2
    }
    class SaveResultType
    class ValidationResult
    class StrEnum
    class TbAuditLog {
        +string Action
        +Guid EntityId
        +string Entity
        +string Details
    }
    class TbRefreshToken {
        +string Token
        +DateTime ExpireAt
        +Guid UserId
        +Guid SessionId
    }
    class TbUserSession {
        +Guid UserId
        +string UserAgent
        +string IpAddress
    }
    class SharedKernelAppUser
    class SharedKernelAppRole

    SharedKernelBaseTable <|-- TbAuditLog
    SharedKernelBaseTable <|-- TbRefreshToken
    SharedKernelBaseTable <|-- TbUserSession
    SharedKernelBaseTable --> CurrentStateType : uses
    SharedKernelAppUser --> TbRefreshToken : owns
    SharedKernelAppUser --> TbUserSession : owns
```

`SharedKernelDbContext` applies a global convention to every `SharedKernelBaseTable` descendant: GUID primary key, required audit columns with `PropertySaveBehavior.Ignore` after save, user foreign keys with `DeleteBehavior.Restrict`, and a required `CurrentState`. All strings default to max length 100.

---

## 9. Repository and Unit-of-Work contracts

Persistence is hidden behind generic interfaces declared in `Da.Contracts`. `Bl` and `Api` code against those contracts, never against `DbSet<T>` directly.

```mermaid
classDiagram
    class ISharedKernelQueryRepo {
        <<interface>>
        +GetAllAsync(ct)
        +FindAsync(predicate, ct)
        +ProjectAsync(selector, ct)
        +CountAsync(predicate, ct)
        +IsExistsAsync(predicate, ct)
        +GetPagedAsync(query, ct)
    }
    class ISharedKernelTableQryRepo {
        <<interface>>
        +GetByIdAsync(id, ct)
        +GetByIdsAsync(ids, ct)
        +LoadTrackedAsync(id, ct)
    }
    class ISharedKernelTableCmdRepo {
        <<interface>>
        +AddAsync(entity, ct)
        +UpdateAsync(entity, ct)
        +ChangeStatusAsync(id, status, ct)
        +HardDeleteAsync(id, ct)
    }
    class ISharedKernelViewRepo {
        <<interface>>
        +GetAllAsync(ct)
        +FindAsync(predicate, ct)
    }
    class ISharedKernelUnitOfWork {
        <<interface>>
        +BeginTransactionAsync(ct)
        +CommitAsync(ct)
        +RollbackAsync(ct)
        +SaveChangesAsync(ct)
    }

    ISharedKernelQueryRepo <|-- ISharedKernelTableQryRepo
    ISharedKernelQueryRepo <|-- ISharedKernelViewRepo
```

Every implementation is registered **Scoped** by `AddSharedKernel()` in `Api/Extentions/ServiceCollectionExtensions.cs`, which also registers `IUserSessionService`, `IRefreshToken`, `IToken`, `IEmailing`, `ICrudPublisher` and `IAuditLog`.

---

## 10. Testing map

One test project per source layer, so a change can usually be verified without booting the whole application.

```mermaid
flowchart LR
    subgraph TestProjects["Test/ - xUnit + Moq + coverlet"]
        TD["Domains.Test<br/>value types & domain models<br/>no mocks needed"]
        TDa["Da.Test<br/>EF Core InMemory<br/>repos + UoW"]
        TBl["Bl.Test<br/>Moq<br/>services, helpers, events, validators"]
        TApi["Api.Tests<br/>Moq<br/>controllers, filters, middlewares, DI"]
    end

    TD --> Dom["SharedKernel.Domains"]
    TDa --> Da["SharedKernel.Da"]
    TBl --> Bl["SharedKernel.Bl"]
    TApi --> Api["SharedKernel.Api"]

    style TD fill:#e8f5e9
    style TDa fill:#e3f2fd
    style TBl fill:#fff3e0
    style TApi fill:#fce4ec
```

Run everything with `dotnet test SharedKernel.sln`, or a single layer with `dotnet test Test/Da/SharedKernel.Da.Test.csproj`.

---

## 11. Clean-code conventions

| Convention | Where it is enforced | Why it matters |
| --- | --- | --- |
| Dependency rule (outer → inner) | `.csproj` project references | The domain stays portable and testable |
| Programming to interfaces | `Bl/Contracts`, `Da/Contracts` | Implementations (EF, SMTP, JWT) are replaceable via DI |
| Single responsibility | One service/repository per concern | Small units, easy to test with Moq |
| Open/closed via generics | `SharedKernelBaseService<Tb, Dto, TDbContext>`, generic repos | New entities reuse CRUD plumbing; only mapping hooks are added |
| Explicit use-case inputs | `PagedQuery`, `Filter`, DTOs, `CancellationToken` | No hidden ambient state; cancellable async all the way |
| Meaningful states, no boolean flags | `CurrentStateType` (`Deleted = 0`, `Active`, `InActive`) | Soft delete and status changes share one model |
| Immutable audit metadata | `SharedKernelDbContext` sets `PropertySaveBehavior.Ignore` for `CreatedAt` / `CreatedBy` | History cannot be rewritten by an update |
| Exception translation | `DataAccessException`, `BusinessLogicException`, `MappingException`, `NotFoundException` | Layer-specific failures become consistent errors |
| One response shape | `ApiResponse<T>`, `HeaderPagination`, RFC 7807 `ProblemDetails` | Predictable API contract for clients |
| Cross-cutting concerns as middleware/filters | `ErrorHandling`, `Idempotency`, `EventsSubscription`, `TrimStringsFilter` | Controllers stay focused on use cases |
| Resources instead of hard-coded text | `ResMessages`, `ResLabels`, `ResActions` | Localization-ready user-facing messages |
| Testability by construction | Constructor injection, interfaces, EF InMemory tests | No static dependencies to unwind in unit tests |

---

## 12. Where the design bends the strict rule

Strict Clean Architecture puts **all** ports in the application layer and makes infrastructure implement them. This repository uses a pragmatic layered variant: the repository contracts live in `Da.Contracts`, so `Bl` still compiles against the persistence layer. The inversion is achieved for user/token/email services (contracts in `Bl.Contracts`, implementations in `Api`/`Bl.Services`).

```mermaid
flowchart LR
    subgraph Current["Current - layered / pragmatic"]
        direction TB
        cApi["Api"] --> cBl["Bl"]
        cBl -->|"imports Da.Contracts"| cDa["Da"]
        cDa --> cDom["Domains"]
    end

    subgraph Ideal["Strict Clean Architecture - improvement path"]
        direction TB
        iApi["Api"] --> iBl["Bl + Ports"]
        iDom["Domains"]
        iInfra["Da / Infrastructure"] -.->|"implements ports"| iBl
        iInfra --> iDom
        iBl --> iDom
    end
```

Trade-offs:

- **Benefit:** fewer interfaces to maintain; a small shared kernel ships a complete, working persistence stack out of the box.
- **Cost:** `Bl` unit tests must reference EF Core types (`DbContext` appears in generic constraints), and swapping persistence means replacing `Da` itself, not just an implementation of a Bl-owned port.
- **Practical rule to keep it clean:** never let a `Domains` type reference `Da`, `Bl` or `Api`, and never let a controller touch a repository or `DbContext` directly.

---

## 13. Adding a feature — the intended path

```mermaid
flowchart TD
    S1["1. Define or reuse entity in Domains<br/>derive from SharedKernelBaseTable"] --> S2
    S2["2. Add EF configuration in Da/Config<br/>DbContext conventions do the rest"] --> S3
    S3["3. Use the generic repositories + UoW<br/>no new plumbing needed"] --> S4
    S4["4. Add a DTO in Bl/Dtos"] --> S5
    S5["5. Derive a service from<br/>SharedKernelBaseService(Tb, Dto, TDbContext)<br/>implement ToDto / ToEntity"] --> S6
    S6["6. Expose it through a controller<br/>return ApiResponse(T)"] --> S7
    S7["7. Register new services in AddSharedKernel()"] --> S8
    S8["8. Add tests in the matching Test/ project"] --> S9
    S9["9. Optional: publish CrudEventArgs<br/>for automatic audit logging"]
```

**Checklist before merging**

- [ ] Dependencies still point inward (no `Domains` → outer references).
- [ ] All public APIs accept `CancellationToken` and are async where I/O happens.
- [ ] New services are registered with the correct lifetime (Scoped for per-request work).
- [ ] Mapping exceptions are wrapped in `MappingException`, business failures in `BusinessLogicException`.
- [ ] A diagram above was updated if the layer structure changed.

---

*Diagrams describe the repository as of `net10.0` / EF Core 9 / FluentValidation 12. See [`../README.md`](../README.md) for the full feature list and setup instructions.*
