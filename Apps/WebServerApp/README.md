# WebServerApp

[⬆ SysWeaver.Services overview](../../README.md)

> The bare minimum SysWeaver web server as a desktop application (Windows and Linux): a window with an embedded browser that shows a loading screen while the services load, then the web UI.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Desktop application (Windows, Linux) |

## Purpose

The [WebServerService](../../WebServerService/README.md) setup hosted as a native desktop application instead of an OS service, and a starting point for new desktop applications: add folders to serve or more micro services to the manifest without writing code.

## How it fits into SysWeaver

The executable only contains the entry point, `AppHost.Run` of [SysWeaver.OsApplication](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.OsApplication/README.md); the window is [SysWeaver.OsApplication.Win32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsApplication.Win32NT/README.md) (Win32 window, WebView2) on Windows and [SysWeaver.OsApplication.Linux](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsApplication.Linux/README.md) (GTK window, WebKitGTK) on Linux: the project targets both (`net11.0-windows` and `net11.0`). The services are the SysWeaver web platform composed in the manifest.

## Key features

- The services of WebServerService: authentication with `SimpleAuthorizer` (users in `C:\Keys\WebServerApp_Users.txt`), `AuthManagerService`, `LoginService`, `FileHttpServerModule` with an empty `Folders` list and the standard web UI services
- No http server in the manifest: on Windows the web UI is served in process to the window (`https://webserverapp.localhost/`), no port is opened, so no certificate, firewall rule or elevation is needed and nothing else can connect; on Linux it is served on a loopback prefix (`http://127.0.0.1:28450`, the port is derived from the name). A commented `NetHttpServerService` entry (`http://localhost:47811`) shows how to make it reachable from other applications too (the window then uses that server)
- Loading screen (the application icon, name, progress and the last line of the log), then `index.html` (the app shell, with its back button)
- A title bar with Back, Forward, Reload and Home buttons (light or dark, as the OS)
- Downloads ask where to save the file (the save dialog of the OS), like `Save as` in a native application
- One instance per user session, the window position is remembered

## Key components

- [`WebServerAppProgram.cs`](WebServerAppProgram.cs) — the entry point: `AppHost.Run` with the name `WebServerApp`
- [`WebServerApp.Services.json`](WebServerApp.Services.json) — the service manifest (copied to the output folder)
- [`WebServerApp.ico`](WebServerApp.ico) — the application icon (16 to 256 pixels), also shown on the loading screen (copied next to the executable for Linux)
- [`WebServerApp.csproj`](WebServerApp.csproj) — the project (`WinExe`, `net11.0-windows` with the Windows back-end and `net11.0` with the Linux back-end) and its SysWeaver references

## Using it

Run `WebServerApp.exe` (Windows) or `dotnet WebServerApp.dll` from the `net11.0` output (Linux, needs `libwebkit2gtk-4.1-0`). `devtools` as an argument enables the browser developer tools (they are on when a debugger is attached).

Serve a folder by adding it to the `FileHttpServerModule` (see [WebServerService](../../WebServerService/README.md)). To reach the web UI and api's from other applications or computers, enable the `NetHttpServerService` entry at the end of the manifest (change the port if 47811 is used by another application).

## Limitations and considerations

- Windows needs the WebView2 runtime (part of Windows 11), Linux WebKitGTK 2.40 or later (`webkit2gtk-4.1`).
- The browser keeps the sign in and settings per origin: switching between the in process server and a manifest server (or changing its port) starts from scratch.
- On Windows without a manifest server, links that leave the application (ex: e-mail verification links) can't be opened in another browser.
- The log (`WebServerApp.log`) and errors (`WebServerApp.err`) are next to the executable.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`WebServerApp.csproj`](WebServerApp.csproj)
- **Builds on:** [SysWeaver.OsApplication.Win32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsApplication.Win32NT/README.md), [SysWeaver.OsApplication.Linux](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsApplication.Linux/README.md), [SysWeaver.IsoData](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.IsoData/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md)
- **See also:** [WebServerService](../../WebServerService/README.md) (the same services as an OS service)
