# HttpBenchService

[⬆ SysWeaver.Services overview](../README.md)

> A service host for the HTTP bench: performance tests a SysWeaver web server from a web page (many workers call a selection of public end points for a while, then a report with SysWeaver tables and charts).

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application (development host) |

## Purpose

Run the [SysWeaver.HttpBench](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpBench/README.md) service on a developer machine, to measure how a SysWeaver server performs under load without writing a test program.

## How it fits into SysWeaver

```mermaid
flowchart LR
  Page["httpbench/bench.html"] --> Bench["HttpBenchService<br/>(SysWeaver.HttpBench)"]
  Bench --> Core["SysWeaver.HttpBench.Core<br/>(workers)"]
  Core -->|HTTP requests| Target["tested SysWeaver server<br/>(or this host itself)"]
```

The executable only contains the entry point; the bench service, its API's and page come from [SysWeaver.HttpBench](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpBench/README.md), the tests run in [SysWeaver.HttpBench.Core](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpBench.Core/README.md). The host runs the same services as SwServerManager (except the folder sync and server manager), so it can also test itself (the workers then share the cpu with the server).

## Key features

- `SysWeaver.HttpBench.HttpBenchService`: the page `httpbench/bench.html` (menu *Debug / HTTP bench*) and the API's under `Api/httpbench/...`; `"Auth": null`, so anyone may run tests (a developer configuration)
- Authentication with `SimpleAuthorizer` (users in `$(KeyFolder)/HttpBench_Users.txt`), `AuthManagerService` and `LoginService`
- The web UI services `StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService` (`"Auth": null`), `WebMenuService`, `TypeService`, plus `ChartJsService`, `FileUploaderService` and `MediaService`
- `NetHttpServerService` listening on `http://localhost:7480/` (no certificate, no elevation needed)

## Key components

- [`HttpBenchServiceProgram.cs`](HttpBenchServiceProgram.cs) — the entry point: `ServiceHost.Run` with service name `SysWeaver.HttpBench`, no elevation, no restart on failure
- [`HttpBenchService.Services.json`](HttpBenchService.Services.json) — the service manifest (copied to the output folder)
- [`HttpBenchService.csproj`](HttpBenchService.csproj) — the project and its SysWeaver references

## Using it

```bat
dotnet run --project HttpBenchService -- debug
```

Open <http://localhost:7480/httpbench/bench.html>, or the app shell and *Debug / HTTP bench*. The bench service in the manifest:

```json
{
  "Type": "SysWeaver.HttpBench.HttpBenchService, SysWeaver.HttpBench",
  "Params": {
    "Auth": null
  }
}
```

The page, the end points and the service parameters are described in [SysWeaver.HttpBench](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpBench/README.md). To run tests without a page (scripts, CI), use the [HttpBench](https://github.com/dosh1974/SysWeaver.Tools/blob/main/HttpBench/README.md) console tool: it reads the parameter files that the page exports.

## Limitations and considerations

- `"Auth": null` lets anyone who reaches the host start tests (load on any server it can reach): fine on a developer machine listening on `localhost`, never on a server that others can reach.
- Testing the host itself measures a server that shares the cpu with the workers.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`HttpBenchService.csproj`](HttpBenchService.csproj)
- **Builds on:** [SysWeaver.HttpBench](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpBench/README.md), [SysWeaver.HttpServer.ExploreModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.ExploreModule/README.md), [SysWeaver.HttpServer.IconModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.IconModule/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.ChartJs](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.ChartJs/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.FileUploader](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.FileUploader/README.md), [SysWeaver.MicroService.HttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.HttpServer/README.md), [SysWeaver.MicroService.Media](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Media/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.MicroServices.ServiceManager](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.ServiceManager/README.md), [SysWeaver.OsServices.ServiceHostFactoryUnix](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryUnix/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Security](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md)
