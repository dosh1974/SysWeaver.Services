# FakeEmailService

[⬆ SysWeaver.Services overview](../README.md)

> Stand-alone fake email server for development and testing: hosts SysWeaver.Email.Fake and its web inbox behind an authenticated HTTPS web UI.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |

## Purpose

Give developers and testers a mail "server" where sent emails are kept in memory and can be inspected, and where incoming emails and failures can be simulated, without sending real email.

## How it fits into SysWeaver

```mermaid
flowchart LR
  Apps["services under test"] -->|send| Fake["FakeEmailService<br/>(SysWeaver.Email.Fake)"]
  Home["app/Home.html"] -->|forwards| Inbox["fakeEmail/index.html"]
  Inbox --> Fake
```

The executable contains the entry point and an empty marker class, `FakeEmailServiceFiles`, that is listed in the manifest so the assembly's embedded web pages (`srcWeb/app`: a `Home.html` / `Welcome.html` that forward to the inbox at `fakeEmail/index.html`) are served. The email functionality comes from [SysWeaver.Email.Fake](https://github.com/dosh1974/SysWeaver/blob/main/Communication/SysWeaver.Email.Fake/README.md).

## Key features

- `FakeEmailService` (sender `noreply@fakeemail.sysweaver.com`): the in-memory inbox, its web UI and the email API's
- `FakeEmailServiceFiles`: the embedded `app/Home.html` / `app/Welcome.html` pages that open the inbox
- Authentication with `SimpleAuthorizer` (users in `C:\Keys\FakeEmailUsers.txt`), `AuthManagerService` and `LoginService`
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`), `ChartJsService`, `ExcelService` and `ChartJsExcelService` (GemBox license in `C:\Keys\GemBox.Spreadsheet.txt`)
- `NetHttpServerService` listening on `https://*:443/` (basic auth allowed) with a `SelfSignedCertificateProvider` certificate for `fakeemail.sysweaver.com`, and `FirewallHandler`

## Key components

- [`FakeEmailServiceProgram.cs`](FakeEmailServiceProgram.cs) — the entry point (`ServiceHost.Run` with service name `FakeEmailService`, runs elevated) and the marker class `FakeEmailServiceFiles`
- [`FakeEmailService.Services.json`](FakeEmailService.Services.json) — the service manifest (copied to the output folder)
- [`FakeEmailService.csproj`](FakeEmailService.csproj) — the project, its SysWeaver references and the `EmbedLocal` build step that compresses and embeds `srcWeb`
- [`srcWeb/app/`](srcWeb/app/README.md) — the embedded pages

## Using it

`FakeEmailService debug` runs it in the console, `FakeEmailService install` / `start` installs and runs it as an OS service (requires elevation).

The fake email service in the manifest:

```json
{
  "Type": "SysWeaver.Email.FakeEmailService, SysWeaver.Email.Fake",
  "Params": {
    "From": "noreply@fakeemail.sysweaver.com",
    "Auth": null
  }
}
```

## Limitations and considerations

- Emails are only kept in memory; they are lost when the service stops.
- The build runs `..\..\SysWeaver\_tools\compress\Compress.exe` (Windows executable) to Brotli-compress `srcWeb` into the embedded `web` folder.
- The shipped manifest is the author's own configuration (key files, host name); adapt before use.
- The fake service's `"Auth"` is `null` (the default, as the original), so its messages, API's and menu items are open to everyone who reaches the server, including the services that send through it. When others can reach it, set it to the roles of your testers (ex: `"Ops,Dev,Debug"`); the services that send through it then need such a user too.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |
| [`srcWeb/`](srcWeb/README.md) | Source of the embedded `app/Home.html` / `app/Welcome.html` pages showing the fake inbox (Brotli compressed into `web` at build time) |

## Relationships

- **Project:** [`FakeEmailService.csproj`](FakeEmailService.csproj)
- **Builds on:** [SysWeaver.IsoData](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.IsoData/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.ChartJs.Excel](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.ChartJs.Excel/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.OsServices.ServiceHostFactoryUnix](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryUnix/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Security.Acme](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security.Acme/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md), [SysWeaver.Email.Fake](https://github.com/dosh1974/SysWeaver/blob/main/Communication/SysWeaver.Email.Fake/README.md)
