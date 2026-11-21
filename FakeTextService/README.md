# FakeTextService

[⬆ SysWeaver.Services overview](../README.md)

> Stand-alone fake text message server for development and testing: hosts SysWeaver.TextMessage.Fake with a web UI behind an authenticated HTTPS server.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |

## Purpose

Give developers and testers a text message (SMS) "provider" where sent messages are kept in memory per phone number, and where delivery, failures and incoming messages can be simulated, without sending real messages.

## How it fits into SysWeaver

```mermaid
flowchart LR
  Apps["services under test"] -->|send| Fake["FakeTextMessageService<br/>(SysWeaver.TextMessage.Fake)"]
  Page["app/Home.html<br/>(text.js)"] -->|Api/FakeIncoming| Fake
  Page -->|Api/MessageTable| Fake
```

The executable contains the entry point and an empty marker class, `FakeTextServiceFiles`, that is listed in the manifest so the assembly's embedded web pages (`srcWeb/app`: `Home.html`, `Welcome.html`, `text.js`, `text.css`) are served. The text message functionality comes from [SysWeaver.TextMessage.Fake](https://github.com/dosh1974/SysWeaver/blob/main/Communication/SysWeaver.TextMessage.Fake/README.md).

## Key features

- `FakeTextMessageService`: the in-memory messages, the API's and the message table
- `FakeTextServiceFiles`: the embedded `app/Home.html` / `app/Welcome.html` page, a form that sends a text from a phone to the system above a live table of all messages
- Authentication with `SimpleAuthorizer` (users in `C:\Keys\FakeTextUsers.txt`), `AuthManagerService` and `LoginService`
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`), `ChartJsService`, `ExcelService` and `ChartJsExcelService` (GemBox license in `C:\Keys\GemBox.Spreadsheet.txt`)
- `NetHttpServerService` listening on `https://*:443/` (basic auth allowed) with a `SelfSignedCertificateProvider` certificate for `faketext.sysweaver.com`, and `FirewallHandler`

## Key components

- [`FakeTextServiceProgram.cs`](FakeTextServiceProgram.cs) — the entry point (`ServiceHost.Run` with service name `FakeTextService`, runs elevated) and the marker class `FakeTextServiceFiles`
- [`FakeTextService.Services.json`](FakeTextService.Services.json) — the service manifest (copied to the output folder)
- [`FakeTextService.csproj`](FakeTextService.csproj) — the project, its SysWeaver references and the `EmbedLocal` build step that compresses and embeds `srcWeb`
- [`srcWeb/app/`](srcWeb/app/README.md) — the embedded page, its script and style sheet

## Using it

`FakeTextService debug` runs it in the console, `FakeTextService install` / `start` installs and runs it as an OS service (requires elevation).

The fake text message service in the manifest:

```json
{
  "Type": "SysWeaver.TextMessage.FakeTextMessageService, SysWeaver.TextMessage.Fake",
  "Params": {
    "Auth": null
  }
}
```

## Limitations and considerations

- Messages are only kept in memory; they are lost when the service stops.
- The build runs `..\..\SysWeaver\_tools\compress\Compress.exe` (Windows executable) to Brotli-compress `srcWeb` into the embedded `web` folder.
- The shipped manifest is the author's own configuration (key files, host name); adapt before use.
- The fake service's `"Auth"` is `null` (the default, as the original), so its messages, API's and menu items are open to everyone who reaches the server, including the services that send through it. When others can reach it, set it to the roles of your testers (ex: `"Ops,Dev,Debug"`); the services that send through it then need such a user too.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |
| [`srcWeb/`](srcWeb/README.md) | Source of the embedded `app/Home.html` / `app/Welcome.html` pages with the send form and message table (Brotli compressed into `web` at build time) |

## Relationships

- **Project:** [`FakeTextService.csproj`](FakeTextService.csproj)
- **Builds on:** [SysWeaver.IsoData](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.IsoData/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.ChartJs.Excel](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.ChartJs.Excel/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.OsServices.ServiceHostFactoryUnix](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryUnix/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Security.Acme](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security.Acme/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md), [SysWeaver.TextMessage.Fake](https://github.com/dosh1974/SysWeaver/blob/main/Communication/SysWeaver.TextMessage.Fake/README.md)
