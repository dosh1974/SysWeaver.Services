# SwLanCertManager

[⬆ SysWeaver.Services overview](../README.md)

> Central LAN certificate manager: hosts SysWeaver.MicroService.LanCertificateManager so that other SysWeaver machines can obtain and renew certificates for LAN host names.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |
| **Platform** | Windows (only the Win32NT service host factory is referenced; elsewhere only the console verbs work) |

## Purpose

Give internal machines valid HTTPS certificates for LAN host names from one place, instead of managing certificates on each machine. Machines that use the `LanCertificateProvider` from [SysWeaver.Security](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security/README.md) request and renew their certificates from this service.

## How it fits into SysWeaver

```mermaid
flowchart LR
  M1["machine A: LanCertificateProvider"] --> LCM["SwLanCertManager<br/>LanCertificateManagerService"]
  M2["machine B: LanCertificateProvider"] --> LCM
  LCM --> Acme["ACME (Let's Encrypt by default)"]
```

## Key features

- `LanCertificateManagerService`: issues and renews the LAN certificates through ACME; `Email` and `Domains` are left empty in the shipped manifest (must be filled in)
- Authentication with `SimpleAuthorizer` (users, including the client machines' service accounts, in `$(KeyFolder)/LanCertManager_Users.txt`), `AuthManagerService` and `LoginService`
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`): an admin web UI
- `NetHttpServerService` listening on `https://*` with a `LanCertificateProvider` certificate, and `FirewallHandler`; `SelfSignedCertificateProvider` and `AcmeCertificateProvider` alternatives are commented out

## Key components

- [`SwLanCertManagerProgram.cs`](SwLanCertManagerProgram.cs) — the entry point: `ServiceHost.Run` with service name `SysWeaver.LanCert`, runs elevated, restarts on failure
- [`SwLanCertManager.Services.json`](SwLanCertManager.Services.json) — the service manifest (copied to the output folder)
- [`SwLanCertManager.csproj`](SwLanCertManager.csproj) — the project and its SysWeaver references

## Using it

`SwLanCertManager debug` runs it in the console, `SwLanCertManager install` / `start` installs and runs it as a Windows service (requires elevation). `$(KeyFolder)` defaults to `C:\Keys` on Windows (configurable with the `KeyFolder` key in `SwLanCertManager.Config.json`).

The manager in the manifest (fill in the ACME account e-mail and the domains):

```json
{
  "Type": "SysWeaver.MicroService.LanCertificateManagerService, SysWeaver.MicroService.LanCertificateManager",
  "Params": {
    "Email": "",
    "Domains": [ "", "" ]
  }
}
```

## Limitations and considerations

- The manager is a single point of trust and availability for all LAN certificates.
- `Email` and `Domains` must be configured before certificates can be issued.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`SwLanCertManager.csproj`](SwLanCertManager.csproj)
- **Used by:** every SysWeaver server with a `LanCertificateProvider` (ex: [ReverseProxyClient](../ReverseProxyClient/README.md), [SwServerManager](../SwServerManager/README.md), [WebServerService](../WebServerService/README.md))
- **Builds on:** [SysWeaver.HttpServer.ExploreModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.ExploreModule/README.md), [SysWeaver.HttpServer.IconModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.IconModule/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.HttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.HttpServer/README.md), [SysWeaver.MicroService.LanCertificateManager](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.LanCertificateManager/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md)
