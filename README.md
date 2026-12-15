# Service Fabric: two stateless web APIs

An Azure Service Fabric application with two stateless services.

| Service | Built with | What it serves |
|---|---|---|
| `WebApiCore` | ASP.NET Core on .NET 10, hosted on HTTP.sys | `/api/values` |
| `WebApiOwin` | Web API 2 self-hosted with OWIN, .NET Framework 4.5.2 | a small text API |

`WebApiCore` was moved from ASP.NET Core 1.1 to .NET 10. `WebApiOwin` has not been upgraded yet.

## Build and test

```
cd ServiceFabricStatelessWebApiCore
dotnet test --project WebApiCore.Tests
```

The tests run the web API in memory, so they need no cluster.

## Run on a cluster

This needs Windows, the Service Fabric SDK and runtime 11.5 or later (required for .NET 10),
and Visual Studio's Service Fabric tools. Cluster deployment has not been tried since the upgrade.

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
