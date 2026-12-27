```
                                //////////\   ////\       ////\   //////////\
                              ////\_\_\_////\ ////\       ////\ ////\_\_\_////\
                              ////\     \_\_/ \_////\   ////\_/ ////\     \_\_/
                              \_//////////\     \_////////\_/   \_//////////\
                                \_\_\_\_////\     \_////\_/       \_\_\_\_////\
                              ////\     ////\       ////\       ////\     ////\
                              \_//////////\_/       ////\       \_//////////\_/
                                \_\_\_\_\_/         \_\_/         \_\_\_\_\_/

              ////\     ////\ ////////////\         ////\   ////\ ////////////\ //////////\
              ////\     ////\ ////\_\_\_\_/       //////\   ////\ ////\_\_\_\_/ ////\_\_////\
              ////\     ////\ ////\             ////////\   ////\ ////\         ////\   ////\
              ////\ //\ ////\ ////////\       ////\_////\ ////\_/ ////////\     //////////\_/
              ////\ //\ ////\ ////\_\_/     ////\_/ ////////\_/   ////\_\_/     ////\_\_////\
              //////\_//////\ ////\         ////\   //////\_/     ////\         ////\   ////\
              ////\_/ \_////\ ////////////\ ////\   ////\_/       ////////////\ ////\   ////\
              \_\_/     \_\_/ \_\_\_\_\_\_/ \_\_/   \_\_/         \_\_\_\_\_\_/ \_\_/   \_\_/
```

> ⚠️ **DISCLAIMER**  
>         SysWeaver is used in my personal and professional work.  
>         It's **not** intended for wide public consumption.  
>         I move fast, refactor and break things regularly.  
>         Use at your own risk!  

# OVERVIEW

Ready to run applications (services) built on the [SysWeaver](https://github.com/dosh1974/SysWeaver) framework.  
Each one is a small executable whose `Main` calls `ServiceHost.Run` ([SysWeaver.OsServices](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.OsServices/README.md)); what it does is declared in the service manifest `<Executable>.Services.json` next to the executable (an OS specific `<Executable>.Services.Windows.json` / `.Services.Linux.json` is used instead when present).  
The same executable runs in the console (`<Executable> debug`) or is installed and controlled as an OS service (`<Executable> install`, `start`, `stop`, ...).  

The shipped manifests are the author's own configurations (key files in `C:\Keys` / `$(KeyFolder)`, host names, MySQL, development folders): adapt them before use.  

| Service | Summary |
|---|---|
| [AiChatService](AiChatService/README.md) | AI chat server: a private AI chat for every logged in user, with tools that model, render and export 3D scenes using Blender and browse the web, behind an authenticated HTTPS web UI. |
| [ComfyUiService](ComfyUiService/README.md) | ComfyUI media server: web API's that create images, svg images, videos, music, speech, sounds and 3D models using ComfyUI workflows, also served as MCP tools, behind an authenticated HTTPS web UI. |
| [ExchangeRateService](ExchangeRateService/README.md) | Stand-alone exchange rate server: hosts SysWeaver.ExchangeRate with fixer.io and exchangeratesapi.io sources behind an authenticated HTTPS web UI and API. |
| [FakeEmailService](FakeEmailService/README.md) | Stand-alone fake email server for development and testing: hosts SysWeaver.Email.Fake and its web inbox behind an authenticated HTTPS web UI. |
| [FakeTextService](FakeTextService/README.md) | Stand-alone fake text message server for development and testing: hosts SysWeaver.TextMessage.Fake with a web UI behind an authenticated HTTPS server. |
| [HttpBenchService](HttpBenchService/README.md) | Development host for the HTTP bench service: a web page that performance tests a SysWeaver server (many workers call its public end points, then a report with tables and charts). |
| [IpLocationService](IpLocationService/README.md) | Stand-alone IP geolocation server: hosts SysWeaver.IpLocation with commercial web API sources and a MySQL cache behind an authenticated HTTPS web UI and API. |
| [ReverseProxyClient](ReverseProxyClient/README.md) | Example reverse proxy client: connects out to a ReverseProxyServer so that this machine's web end points become reachable through the public server. |
| [ReverseProxyServer](ReverseProxyServer/README.md) | Example public facing reverse proxy server: reverse proxy clients connect to it, and it routes incoming HTTPS requests to their end points. |
| [SwLanCertManager](SwLanCertManager/README.md) | Central LAN certificate manager: hosts SysWeaver.MicroService.LanCertificateManager so that other SysWeaver machines can obtain and renew certificates for LAN host names. |
| [SwServerManager](SwServerManager/README.md) | Per-machine server manager: hosts SysWeaver.MicroService.ServerManager and FolderSync to deploy, control and monitor the SysWeaver services and folders on a host, on Windows and Linux. |
| [TranslationService](TranslationService/README.md) | Translation server: an LLM based translator (Google Gemini in the shipped manifest) behind a memory and MySQL cache, exposed as a web API (with a translation editor) for other SysWeaver services. |
| [WebServerService](WebServerService/README.md) | Bare minimum SysWeaver web server: authentication, login, the standard web UI services and HTTPS with a LAN certificate, ready to serve your own folders. |

Desktop applications (in `Apps`):

| Application | Description |
|---|---|
| [WebServerApp](Apps/WebServerApp/README.md) | The bare minimum web server as a desktop application (Windows and Linux): a window with an embedded browser (WebView2 / WebKitGTK) that shows a loading screen while the services load, then the web UI (on Windows served in process, no port is opened). |

## PLATFORM
- All projects target **.NET 11** (`net11.0`) with runtime async (`<Features>runtime-async=on</Features>`).
- Each project has a folder publish profile `Properties/PublishProfiles/FolderProfile.pubxml` producing a self-contained **win-x64** build in `bin\publish\...`; `SwServerManager` also has a **linux-x64** profile. `ExchangeRateService`, `IpLocationService` and `TranslationService` set `RuntimeIdentifiers` to `win-x64` only.
- `AiChatService`, `ComfyUiService`, `ExchangeRateService`, `FakeEmailService`, `FakeTextService`, `HttpBenchService`, `IpLocationService`, `SwServerManager` and `WebServerService` reference both the Windows and the Unix (systemd / SysVinit) service host factories; `ReverseProxyClient`, `ReverseProxyServer`, `SwLanCertManager` and `TranslationService` only reference the Windows one, so they can only be installed as Windows services.
- The desktop applications in `Apps` (`WebServerApp`) target `net11.0-windows` and `net11.0` (`WinExe`) and reference the application hosts instead of the service host factories: `SysWeaver.OsApplication.Win32NT` (a Win32 window with WebView2) for Windows, `SysWeaver.OsApplication.Linux` (a GTK window with WebKitGTK) for Linux.

## BUILD  
Building requires that the [SysWeaver](https://github.com/dosh1974/SysWeaver) repository is cloned to the same folder as the [SysWeaver.Services](https://github.com/dosh1974/SysWeaver.Services) repository:  
```
C:\Dev\SysWeaver
C:\Dev\SysWeaver.Services
```
All projects reference SysWeaver projects as `..\..\SysWeaver\...`, and the solution [`SysWeaver.Services.slnx`](SysWeaver.Services.slnx) includes them as `../SysWeaver/...`. The solution also lists the optional `../SysWeaver.Temp/SysWeaver.MicroService.Fenrir` project (an internal repository next to this one; `SwServerManager` only references it when it exists, see [SwServerManager](SwServerManager/README.md)).  
`FakeEmailService` and `FakeTextService` compress their web pages at build time with `..\SysWeaver\_tools\compress\Compress.exe` ([Compress](https://github.com/dosh1974/SysWeaver.Tools/blob/main/Compress/README.md)), so building them requires Windows.  
[`Directory.Build.props`](Directory.Build.props) excludes `GemBox.Spreadsheet.dll` from ReadyToRun compilation (crossgen2 of the .NET 11 SDK crashes on it).  

| Script | What it does |
|---|---|
| [`Build_All.bat`](Build_All.bat) | Publishes (`dotnet publish -c Release -p:PublishProfile=FolderProfile`, with `-f` and the framework of the profile for a project with several target frameworks) every project folder that has a `Properties\PublishProfiles\FolderProfile.pubxml`, into a clean publish folder, and lists the projects that built and failed. Nothing is deployed. It expects the project file to be named like its folder. Pass any argument to skip the pause. |
| [`Build_SwServerManager.bat`](Build_SwServerManager.bat) | Publishes `SwServerManager` with the `WIndows_x64` profile. |
| [`Clean_All.bat`](Clean_All.bat) | Cleans all projects using `..\SysWeaver\_tools\VsClean\VsClean.exe` ([VsClean](https://github.com/dosh1974/SysWeaver.Tools/blob/main/VsClean/README.md)); a full rebuild is needed afterwards. |
