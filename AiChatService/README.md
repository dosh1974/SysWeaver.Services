# AiChatService

[⬆ SysWeaver.Services overview](../README.md)

> AI chat server: a private AI chat for every logged in user, with tools that model, render and export 3D scenes using Blender, behind an authenticated HTTPS web UI.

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
  Blender --> Storage["UserStorageService"]
```

The executable only contains the entry point. The manifest holds:

- Authentication: `SimpleAuthorizer` (users in `$(KeyFolder)/AiChat_Users.txt`, basic auth allowed for API calls), `AuthManagerService`, `LoginService`
- The web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`) and the `FileHttpServerModule` (serves the Blender output folder when no user storage is used)
- `FileUploaderService` and `UserStorageService`: the private files of each user
- `SysWeaver.Chat.ChatService`, `KeyValueStorageAiMemory` and `OpenAiService` (key in `$(KeyFolder)/OpenAI.txt`)
- `BlenderService` ([SysWeaver.AI.Blender](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Blender/README.md)): at most 2 Blender operations at a time, output kept 90 days after its last access
- `UserAiChatService` ([SysWeaver.AI.UserChat](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.UserChat/README.md)): the chat per user, agent "Blender AI" with the Blender tools and a system prompt for 3D work
- `NetHttpServerService` listening on `http://localhost:8194/` and `https://*` with a `LanCertificateProvider` certificate (an `AcmeCertificateProvider` entry is commented out) and `FirewallHandler`

## Key features

- A chat per user, created on login (menu "AI chat"), with the user's files in "My files"
- Blender tools: scene info, create / modify / delete objects, materials, render (EEVEE, Cycles, Workbench), export (GLB, FBX, OBJ, STL, USD ...); `BlenderExecuteCode` (any Blender Python) only for users with the `Blender` or `Debug` token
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

- SysWeaver.AI.Blender, SysWeaver.AI.OpenAI, SysWeaver.AI.UserChat, SysWeaver.Chat, SysWeaver.MicroService.Auth, SysWeaver.MicroService.Edit, SysWeaver.MicroService.FileUploader, SysWeaver.MicroService.NetHttpServer, SysWeaver.MicroService.UserStorage, SysWeaver.MicroServices.Log, SysWeaver.Security.Acme, SysWeaver.Serialization.SwJson and the Windows and Unix service host factories
- Blender 4.2 or later
