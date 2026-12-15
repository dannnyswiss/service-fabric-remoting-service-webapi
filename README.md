# Service Fabric: two stateless web APIs

An Azure Service Fabric application with two stateless services.

| Service | Built with | What it serves |
|---|---|---|
| `WebApiCore` | ASP.NET Core on .NET 10, hosted on HTTP.sys | `/api/values` |
| `WebApiOwin` | Web API 2 self-hosted with OWIN, .NET Framework 4.8.1 | a small text API |

`WebApiCore` was moved from ASP.NET Core 1.1 to .NET 10, and `WebApiOwin` from .NET Framework 4.5.2 to 4.8.1.

## Build and test

```
cd ServiceFabricStatelessWebApiCore
dotnet test --project WebApiCore.Tests
dotnet test --project WebApiOwin.Tests
```

The tests run both APIs in memory, so they need no cluster. `WebApiOwin` needs the .NET Framework 4.8.1 Developer Pack.

## Run on a cluster

This needs Windows, the Service Fabric SDK and runtime 11.5 or later (required for .NET 10),
nodes that have .NET Framework 4.8.1 (Windows Server 2022 or later),
and Visual Studio's Service Fabric tools. Cluster deployment has not been tried since the upgrade.

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
