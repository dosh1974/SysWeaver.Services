# AiChatService

[⬆ SysWeaver.Services overview](../README.md)

> AI chat server: a private AI chat for every logged in user, with tools that model, render and export 3D scenes using Blender and browse the web, behind an authenticated HTTPS web UI.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |

## Purpose

Every user that logs in gets a chat with an AI (OpenAI) that can use the Blender tools of [SysWeaver.AI.Blender](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Blender/README.md): ask for a scene, get a rendered image or an exported model back as a link. Created files are stored in the user's private storage ("My files").

## How it fits into SysWeaver

```mermaid
flowchart LR
  User["browser"] --> Login["LoginService"]
  Login --> UserChat["UserAiChatService<br/>(chat per user)"]
  User --> Chat["ChatService<br/>chat/Chat.html?id=Ai.AiChat"]
  Chat --> Ai["OpenAiService"]
  Ai --> Blender["BlenderService<br/>(headless Blender pool)"]
  Chat --> McpAi["McpAiService<br/>(model 'mcp')"]
  McpAi --> Mcp["McpService<br/>(the user's MCP server)"]
  Agent["external AI agent<br/>(Claude Code, ...)"] --> Mcp
  Ai --> Web["AiWebBrowserService<br/>(Browser tools, webbrowser agent)"]
  Web --> PW["PlaywrightBrowser<br/>(headless Chromium)"]
  Blender --> Storage["UserStorageService"]
```

The executable only contains the entry point. The manifest holds:

- Authentication: `SimpleAuthorizer` (users in `$(KeyFolder)/AiChat_Users.txt`, basic auth allowed for API calls), `AuthManagerService`, `LoginService`
- The web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`) and the `FileHttpServerModule` (serves the Blender output folder when no user storage is used)
- `FileUploaderService` and `UserStorageService`: the private files of each user
- `SysWeaver.Chat.ChatService`, `KeyValueStorageAiMemory` and `OpenAiService` (key in `$(KeyFolder)/OpenAI.txt`)
- `McpService` ([SysWeaver.AI.McpService](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.McpService/README.md)): the temporary MCP servers of the users (the main `/mcp` server serves no service tools, admins only) and `McpAiService` ([SysWeaver.AI.Mcp](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Mcp/README.md)): the model "MCP agent", answered by an external AI agent over the user's MCP server (before `OpenAiService` in the manifest: the newest AI service is the default one, OpenAI stays the default)
- `BlenderService` ([SysWeaver.AI.Blender](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Blender/README.md)): at most 2 Blender operations at a time, output kept 90 days after its last access
- `PlaywrightBrowser` ([SysWeaver.WebBrowser.Playwright](https://github.com/dosh1974/SysWeaver/blob/main/Internet/SysWeaver.WebBrowser.Playwright/README.md)): a headless Chromium bundled with the app
- `AiWebBrowserService` ([SysWeaver.AI.Web](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Web/README.md)): the Browser tools and the `webbrowser` agent, for users with `Admin` or `Debug` (also `BrowserRunScript`); pages on this machine and the private networks are refused, at most 6 windows per user, closed after 20 minutes unused
- `UserAiChatService` ([SysWeaver.AI.UserChat](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.UserChat/README.md)): the chat per user, agent "Blender AI" with the Blender and the Browser tools and a system prompt for 3D work (and the web)
- `NetHttpServerService` listening on `http://localhost:8194/` and `https://*` with a `LanCertificateProvider` certificate (an `AcmeCertificateProvider` entry is commented out) and `FirewallHandler`

## Key features

- A chat per user, created on login (menu "AI chat"), with the user's files in "My files"
- Blender tools: scene info, create / modify / delete objects, materials, render (EEVEE, Cycles, Workbench), export (GLB, FBX, OBJ, STL, USD ...); `BlenderExecuteCode` (any Blender Python) only for users with the `Blender` or `Debug` token
- Web browsing for `Admin` / `Debug` users: open and read pages, click, type, screenshots, popups, dialogs, downloads saved to the chat's files, and the `webbrowser` agent for longer tasks
- An external AI agent instead of OpenAI: select the model "MCP agent" in the chat, chat menu > "MCP agent" starts the user's MCP server and shows its url, API key, a client configuration and a prompt; the agent loops on `ChatNext` / `ChatRespond` and the chat's tools (and agents) run here as the user; it starts a subagent of its own for each agent of the chat, so they work in parallel
- The Blender web API's under `Api/blender/` (ex: `GetStatus` for users with `Ops` or `Debug`)

## Key components

- [`AiChatServiceProgram.cs`](AiChatServiceProgram.cs) — the entry point: `ServiceHost.Run` with service name `AiChatService`
- [`AiChatService.Services.json`](AiChatService.Services.json) — the service manifest (copied to the output folder)
- [`AiChatService.csproj`](AiChatService.csproj) — the project and its SysWeaver references
- [`Properties/`](Properties/README.md) — the publish profile

## Using it

Create the users file `$(KeyFolder)/AiChat_Users.txt`, one user per line as `name:password:tokens:domain` (ex: `alice:<password>:Blender:`), and put the OpenAI key in `$(KeyFolder)/OpenAI.txt`. Blender must be installed (the newest one in `Program Files\Blender Foundation` is used).

`AiChatService debug` runs it in the console (listening on `https://*` and adding firewall rules needs an elevated console); `AiChatService install` / `start` installs and runs it as an OS service (requires elevation). Log in and open "AI chat".

## Dependencies

- SysWeaver.AI.Blender, SysWeaver.AI.Mcp, SysWeaver.AI.OpenAI, SysWeaver.AI.UserChat, SysWeaver.AI.Web, SysWeaver.WebBrowser.Playwright, SysWeaver.Chat, SysWeaver.MicroService.Auth, SysWeaver.MicroService.Edit, SysWeaver.MicroService.FileUploader, SysWeaver.MicroService.NetHttpServer, SysWeaver.MicroService.UserStorage, SysWeaver.MicroServices.Log, SysWeaver.Security.Acme, SysWeaver.Serialization.SwJson and the Windows and Unix service host factories
- Blender 4.2 or later
