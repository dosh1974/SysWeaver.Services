# ComfyUiService

[⬆ SysWeaver.Services overview](../README.md)

> ComfyUI media server: web API's (and MCP tools) that create images, svg images, videos, music, speech, sounds and 3D models using ComfyUI workflows, behind an authenticated HTTPS web UI.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |

## Purpose

Exposes the task methods of [SysWeaver.AI.ComfyUi](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.ComfyUi/README.md) (`TextToImage`, `ImagesToImage`, `TextToVideo`, `ImagesToVideo`, `TextToMusic`, `TextToSpeech`, `TextToSound`, `ImagesTo3D` and `ImageToSvg`) as web API's and as MCP tools, so that other services, clients and AI agents can create media without knowing anything about the ComfyUI workflows. Drop API format workflows in a workflow folder: they are analyzed at start up and the first one (alphabetically) of each kind is the default.

## How it fits into SysWeaver

```mermaid
flowchart LR
  User["logged in user"] --> Create["ComfyUiCreateService<br/>the Create page"]
  Create --> Comfy
  Client["browser / service"] --> Api["ComfyUiApiService<br/>Api/comfyui/..."]
  Agent["MCP client"] --> Mcp["McpService<br/>/mcp"]
  Mcp --> Api
  Api --> Comfy["ComfyUiService<br/>(workflows)"]
  Comfy --> Server["ComfyUI server<br/>with ComfyUI-Connect"]
```

The executable only contains the entry point. The manifest is the [WebServerService](../WebServerService/README.md) one (plus `MediaService`), extended with five services registered before the http server:

- `ComfyUiService` ([SysWeaver.AI.ComfyUi](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.ComfyUi/README.md)): the ComfyUI client; the workflows in `TaskWorkflowFolders` are loaded and analyzed
- `ComfyUiApiService`: the web API's (`Api/comfyui/TextToImage` etc), each returns the created file with its own mime type (ex: `image/png`, `video/mp4`, `audio/flac`, `model/gltf-binary`, `image/svg+xml`), plus the loaded workflows (`GetWorkflowNames`, `GetDefaultWorkflows`, the *ComfyUI workflows* table)
- `BasicUserStore` ([SysWeaver.Storage](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Storage/README.md)): keeps the *Create* history of each user, encrypted in files on this computer
- `ComfyUiCreateService`: the *Create* page and its web API's (`Api/comfyui/create/...`)
- `McpService` ([SysWeaver.AI.McpService](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.McpService/README.md)): an MCP end point at `/mcp` that exposes the web API's of `ComfyUiApiService` (with several ComfyUI servers `GetServers` lists them and `ServerIndex` asks for one)

## Key features

- The *Create* page, in the menu of every logged in user (`Auth` of `ComfyUiCreateService` = ""; API keys can't use it): select a workflow, fill in a form with presets, view, download or show the result in full screen, and go back to earlier results. The creations run on the server, so the page can be refreshed or left while they run. The settings and stats of the last 50 creations of each user are kept, the created files in memory for at most 24 hours (`KeepFilesHours`, `KeepFilesMb`)
- Media creation web API's, one per ComfyUI task type, with the auth of `ComfyUiApiService` (`Auth` = "service": API keys with the `service` token and users with the `debug` or `dev` token)
- MCP end point `/mcp` (`Auth` = "service", as above; an API key is sent as `Authorization: Bearer <key>`); generated files are returned as urls under `/mcp/data/...` (`ProxyData`, kept in memory for `DataLifetimeMinutes` = 60) and long tool calls (ex: video generation) are streamed as server sent events with a keep alive every 15 seconds
- Authentication with `SimpleAuthorizer` (users in `$(KeyFolder)/ComfyUi_Users.txt`), `AuthManagerService` and `LoginService`
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`) and `MediaService`, so created media can be viewed in the browser
- `NetHttpServerService` listening on `https://*` with a `LanCertificateProvider` certificate (an `AcmeCertificateProvider` entry is commented out) and `FirewallHandler`

## Key components

- [`ComfyUiServiceProgram.cs`](ComfyUiServiceProgram.cs) — the entry point: `ServiceHost.Run` with service name `ComfyUiService`, no elevation needed
- [`ComfyUiService.Services.json`](ComfyUiService.Services.json) — the service manifest (copied to the output folder)
- [`ComfyUiService.csproj`](ComfyUiService.csproj) — the project and its SysWeaver references; copies the workflows in `D:\ComfuUiWorkflowsAPI` to `ComfyUiWorkflows` in the output

## Using it

`ComfyUiService debug` runs it in the console (a manifest that listens on `https://*` or adds firewall rules needs an elevated console); `ComfyUiService install` / `start` installs and runs it as an OS service (requires elevation).

The ComfyUI client in the manifest:

```json
{
  "Type": "SysWeaver.AI.ComfyUiService, SysWeaver.AI.ComfyUi",
  "Params": {
    "EndPoint": "http://127.0.0.1:8188",
    "CredFile": "$(KeyFolder)/ComfyUi.txt",
    "WorkflowFolder": "$(ExecutableDir)/ComfyUiWorkflows",
    "TaskWorkflowFolders": [ "$(ExecutableDir)/ComfyUiWorkflows", "D:\\ComfuUiWorkflowsAPI" ]
  }
}
```

`CredFile` is an optional api key (sent as an `Authorization` header, only needed if ComfyUI is behind an authenticating proxy; ignored when the file doesn't exist). `WorkflowFolder` holds the workflows used by `RunWorkflow`, all `*.json` files in `TaskWorkflowFolders` are analyzed and used by the task methods (a workflow with the same name in a later folder replaces the earlier one).

The build copies the workflows in `D:\ComfuUiWorkflowsAPI` (when that folder exists) to `ComfyUiWorkflows` in the output and publish folders, so they are deployed with the service.

## Limitations and considerations

- Requires a ComfyUI server with [ComfyUI-Connect](https://github.com/Good-Dream-Studio/ComfyUI-Connect) (audio results require a ComfyUI-Connect that also collects `"audio"` outputs).
- A request doesn't return until the workflow has completed (minutes for a video): web API clients need a long time out, MCP clients should accept server sent events.
- The shipped manifest is the author's own configuration (the `D:\ComfuUiWorkflowsAPI` workflow folder, the users file): adapt it before use.
- See the SysWeaver.AI.ComfyUi README for how workflows are analyzed and how to annotate them.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`ComfyUiService.csproj`](ComfyUiService.csproj)
- **Builds on:** [SysWeaver.AI.ComfyUi](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.ComfyUi/README.md), [SysWeaver.AI.McpService](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.McpService/README.md), [SysWeaver.IsoData](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.IsoData/README.md), [SysWeaver.MicroService.AspHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.AspHttpServer/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.Media](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Media/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.OsServices.ServiceHostFactoryUnix](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryUnix/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.Security.Acme](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security.Acme/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md)
