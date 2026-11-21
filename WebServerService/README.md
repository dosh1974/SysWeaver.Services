# WebServerService

[⬆ SysWeaver.Services overview](../README.md)

> Bare minimum SysWeaver web server: authentication, login, the standard web UI services and HTTPS with a LAN certificate, ready to serve your own folders.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |

## Purpose

A minimal, ready to run SysWeaver web server and a starting point for new services: add folders to serve or more micro services to the manifest without writing code.

## How it fits into SysWeaver

The executable only contains the entry point; everything else is the SysWeaver web platform ([SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md) and the standard web UI services) composed in the manifest. [ComfyUiService](../ComfyUiService/README.md) starts from this manifest.

## Key features

- Authentication with `SimpleAuthorizer` (users in `C:\Keys\WebServiceServer_Users.txt`), `AuthManagerService` and `LoginService`
- `FileHttpServerModule` with an empty `Folders` list (add the disc folders to serve)
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`)
- `NetHttpServerService` (HttpListener; the project also references the Kestrel based `AspHttpServerService`, a commented out `Type` line switches to it) listening on `https://*` with a `LanCertificateProvider` certificate (from a [SwLanCertManager](../SwLanCertManager/README.md)), and `FirewallHandler`; a `SelfSignedCertificateProvider` (for `webserver.sysweaver.com`) and an `AcmeCertificateProvider` entry are commented out

## Key components

- [`WebServerServiceProgram.cs`](WebServerServiceProgram.cs) — the entry point: `ServiceHost.Run` with service name `WebServiceServer`, no elevation needed
- [`WebServerService.Services.json`](WebServerService.Services.json) — the service manifest (copied to the output folder)
- [`WebServerService.csproj`](WebServerService.csproj) — the project and its SysWeaver references

The project, executable and manifest are named like the folder (`WebServerService`); the OS service name (`WebServiceServer`) and the users file (`C:\Keys\WebServiceServer_Users.txt`) keep their old name, so an existing installation keeps its data and keys (reinstall the service: the executable name changed).

## Using it

`WebServerService debug` runs it in the console without elevation (`NeedToRunElevated` is false: a manifest that listens on `https://*` or adds firewall rules needs an elevated console); `WebServerService install` / `start` installs and runs it as an OS service (requires elevation).

Serve a folder by adding it to the `FileHttpServerModule`:

```json
{
  "Type": "SysWeaver.Net.FileHttpServerModule, SysWeaver.HttpServer",
  "Params": {
    "Folders": [
      { "DiscFolder": "Some folder", "WebFolder": "", "ClientCacheDuration": 0, "RequestCacheDuration": 0 }
    ]
  }
}
```

## Limitations and considerations

- The `LanCertificateProvider` needs a reachable LAN certificate manager and its key files; without one, enable the commented out `SelfSignedCertificateProvider` (browsers warn about it) or, for a public server, the `AcmeCertificateProvider` (with your own e-mail and domain).

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`WebServerService.csproj`](WebServerService.csproj)
- **Builds on:** [SysWeaver.IsoData](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.IsoData/README.md), [SysWeaver.MicroService.AspHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.AspHttpServer/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.OsServices.ServiceHostFactoryUnix](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryUnix/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Security.Acme](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security.Acme/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md)
