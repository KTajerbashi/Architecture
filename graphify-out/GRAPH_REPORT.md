# Graph Report - Architecture  (2026-11-26)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 181 nodes · 192 edges · 27 communities (12 shown, 15 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 11 edges (avg confidence: 0.79)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `d16cf1e4`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Architecture.ServiceDefaults
- environmentVariables
- http
- http
- _Imports.razor
- Extensions.cs
- IServiceCollection
- Extensions
- Architecture.WebApi.Common.Controllers
- ReconnectModal.razor.js
- App.razor
- Routes.razor
- Error.razor
- Counter.razor
- Weather.razor
- NavLink
- NavMenu
- Home.razor

## God Nodes (most connected - your core abstractions)
1. `Architecture.ServiceDefaults` - 11 edges
2. `Architecture.WebApi` - 8 edges
3. `Extensions` - 6 edges
4. `Architecture.Application` - 6 edges
5. `Architecture.AppHost` - 6 edges
6. `Microsoft.NET.Sdk` - 6 edges
7. `environmentVariables` - 6 edges
8. `http` - 6 edges
9. `https` - 6 edges
10. `http` - 6 edges

## Surprising Connections (you probably didn't know these)
- `Architecture.WebApp` --references--> `Microsoft.NET.Sdk.Web`  [EXTRACTED]
  Src/4.EndPoints/Architecture.WebApp/Architecture.WebApp.csproj → Src/4.EndPoints/Architecture.WebApi/Architecture.WebApi.csproj
- `Architecture.SharedKernel` --references--> `Microsoft.NET.Sdk`  [EXTRACTED]
  Src/SharedKernel/Architecture.SharedKernel/Architecture.SharedKernel.csproj → Src/1.Domain/Architecture.Domain/Architecture.Domain.csproj
- `AuthController` --inherits--> `BaseController`  [EXTRACTED]
  Src/4.EndPoints/Architecture.WebApi/Common/Controllers/AuthController.cs → Src/4.EndPoints/Architecture.WebApi/Common/Controllers/BaseController.cs
- `Architecture.Application` --references--> `Microsoft.NET.Sdk`  [EXTRACTED]
  Src/2.Application/Architecture.Application/Architecture.Application.csproj → Src/1.Domain/Architecture.Domain/Architecture.Domain.csproj
- `Architecture.Infrastructure` --references--> `Microsoft.NET.Sdk`  [EXTRACTED]
  Src/3.Infrastructure/Architecture.Infrastructure/Architecture.Infrastructure.csproj → Src/1.Domain/Architecture.Domain/Architecture.Domain.csproj

## Import Cycles
- None detected.

## Communities (27 total, 15 thin omitted)

### Community 0 - "Architecture.ServiceDefaults"
Cohesion: 0.16
Nodes (21): Aspire.Hosting.AppHost (17.0.0), Aspire.Hosting.Dotnet (17.0.0), Microsoft.AspNetCore.OpenApi (10.0.15), Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15), Microsoft.Extensions.Http.Resilience (10.10.0), Microsoft.Extensions.ServiceDiscovery (10.10.0), OpenTelemetry.Exporter.OpenTelemetryProtocol (1.18.0), OpenTelemetry.Extensions.Hosting (1.18.0) (+13 more)

### Community 1 - "environmentVariables"
Cohesion: 0.12
Nodes (19): ASPIRE_ALLOW_UNSECURED_TRANSPORT, ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL, ASPIRE_RESOURCE_SERVICE_ENDPOINT_URL, ASPNETCORE_ENVIRONMENT, DOTNET_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages (+11 more)

### Community 2 - "http"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 3 - "http"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 4 - "_Imports.razor"
Cohesion: 0.14
Nodes (11): Architecture.WebApp.Components, Architecture.WebApp.Components.Layout, Architecture.WebApp, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web, Microsoft.AspNetCore.Components.Web.RenderMode, Microsoft.AspNetCore.Components.Web.Virtualization (+3 more)

### Community 6 - "IServiceCollection"
Cohesion: 0.15
Nodes (6): Architecture.ServiceDefaults, Architecture.Application, Architecture.WebApi, DependencyInjections, DependencyInjections, DependencyInjections

### Community 7 - "Extensions"
Cohesion: 0.24
Nodes (3): Program, Program, Extensions

### Community 8 - "Architecture.WebApi.Common.Controllers"
Cohesion: 0.25
Nodes (3): Architecture.WebApi.Common.Controllers, AuthController, BaseController

### Community 9 - "ReconnectModal.razor.js"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 10 - "App.razor"
Cohesion: 0.33
Nodes (5): HeadOutlet, ImportMap, ReconnectModal, ResourcePreloader, Routes

### Community 11 - "Routes.razor"
Cohesion: 0.40
Nodes (4): FocusOnNavigate, Found, Router, RouteView

### Community 12 - "Error.razor"
Cohesion: 0.50
Nodes (3): OnInitialized, PageTitle, System.Diagnostics

## Knowledge Gaps
- **35 isolated node(s):** `Aspire.Hosting.AppHost (17.0.0)`, `Aspire.Hosting.Dotnet (17.0.0)`, `Microsoft.AspNetCore.OpenApi (10.0.15)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)`, `Microsoft.Extensions.Http.Resilience (10.10.0)` (+30 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 99 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **15 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Architecture.ServiceDefaults` connect `IServiceCollection` to `_Imports.razor`, `Extensions.cs`?**
  _High betweenness centrality (0.027) - this node is a cross-community bridge._
- **What connects `Aspire.Hosting.AppHost (17.0.0)`, `Aspire.Hosting.Dotnet (17.0.0)`, `Microsoft.AspNetCore.OpenApi (10.0.15)` to the rest of the system?**
  _35 weakly-connected nodes found - possible missing edges._
- **Should `environmentVariables` be split into smaller, more focused modules?**
  _Cohesion score 0.12105263157894737 - nodes in this community are weakly interconnected._
- **Why does `Extensions` connect `Extensions` to `Extensions.cs`?**
  _High betweenness centrality (0.014) - this node is a cross-community bridge._
- **Should `http` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Should `http` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Should `_Imports.razor` be split into smaller, more focused modules?**
  _Cohesion score 0.14285714285714285 - nodes in this community are weakly interconnected._