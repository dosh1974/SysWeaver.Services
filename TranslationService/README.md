# TranslationService

[⬆ SysWeaver.Services overview](../README.md)

> Translation server: an LLM based translator behind a memory and MySQL cache, exposed as a web API (with a translation editor) for other SysWeaver services.

| | |
|---|---|
| **Layer** | Service (application) |
| **Kind** | Application |
| **Platform** | Windows (only the Win32NT service host factory is referenced; elsewhere only the console verbs work) |

## Purpose

Translate each distinct text once for all SysWeaver applications: other servers use this service as their remote translator, new texts are translated by a large language model, and the results are cached in memory and MySQL where they can be reviewed and corrected.

## How it fits into SysWeaver

```mermaid
flowchart LR
  Other["other SysWeaver servers<br/>(remote translator)"] --> Api["TranslatorApiService"]
  Api --> Cache["TranslatorDbCacheService<br/>memory + MySQL"]
  Cache -->|new texts| Llm["LlmTranslator"]
  Llm --> Ai["GoogleAiService<br/>(any IAiService)"]
```

The executable only contains the entry point; the functionality comes from [SysWeaver.MicroService.Translation](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Translation/README.md), [SysWeaver.MicroService.TranslationDbCache](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.TranslationDbCache/README.md), [SysWeaver.AI.LlmTranslator](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.LlmTranslator/README.md) and the AI provider ([SysWeaver.AI.Google](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Google/README.md) in the shipped manifest; [SysWeaver.AI.OpenAI](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.OpenAI/README.md) is also referenced), composed in the manifest. `LlmTranslator` uses whichever `IAiService` is registered.

## Key features

- `GoogleAiService` (Google Gemini, key in `C:\Keys\GoogleGemini.txt`, 300 s network time out) and `LlmTranslator` (low, medium and high quality model names: `gemini-3.1-flash-lite-preview` / `gemini-3.1-pro-preview`; the manifest contains commented alternatives for OpenAI, Cerebras, other Gemini models and a local model)
- `TranslatorDbCacheService` (MySQL, `C:\Keys\MySql.txt`), `TranslatorApiService` (the remote translator API) and `TranslatorDebugService`
- Authentication with `SimpleAuthorizer` (users in `C:\Keys\TranslationUsers.txt`, `AllowBasicAuth` is false, so only API keys can use header auth, and they get the `Service` token), `AuthManagerService` and `LoginService`
- The standard web UI services (`StaticDataHttpServerService`, `ApiHttpServerService`, `IconHttpServerService`, `ExploreHttpServerService`, `WebMenuService`, `TypeService`, `IsoDataService`) and `MySqlApiAuditService` (`Translations` schema)
- `NetHttpServerService` listening on plain `http://*:10101/` (no certificate), with automatic translation of its own web assets and API responses disabled (`AutoTranslate`), and `FirewallHandler`

## Key components

- [`TranslationServiceProgram.cs`](TranslationServiceProgram.cs) — the entry point: `ServiceHost.Run` with service name `SysWeaver.TranslationService`, runs elevated, restarts on failure
- [`TranslationService.Services.json`](TranslationService.Services.json) — the service manifest (copied to the output folder)
- [`TranslationService.csproj`](TranslationService.csproj) — the project and its SysWeaver references

## Using it

`TranslationService debug` runs it in the console, `TranslationService install` / `start` installs and runs it as a Windows service (requires elevation).

The AI provider and the translator in the manifest:

```json
{
  "Type": "SysWeaver.AI.GoogleAiService, SysWeaver.AI.Google",
  "Params": { "NetworkTimeoutSeconds": 300, "CredFile": "C:\\Keys\\GoogleGemini.txt" }
},
{
  "Type": "SysWeaver.AI.LlmTranslator, SysWeaver.AI.LlmTranslator",
  "Params": {
    "LowModel": "gemini-3.1-flash-lite-preview",
    "MediumModel": "gemini-3.1-flash-lite-preview",
    "HighModel": "gemini-3.1-pro-preview"
  }
}
```

## Limitations and considerations

- Listens on plain HTTP; intended for a trusted network (or behind a proxy).
- The AI provider and `LlmTranslator` must match: the model names have to be models of the provider (and, for an OpenAI compatible provider, of its `EndPoint` and key file).
- Requires a MySQL server for the translation cache and the API audit.
- The shipped manifest is the author's own configuration (key files, relative `FileHttpServerModule` folders into a SysWeaver clone); adapt before use.

## Folder layout

| Folder | Content |
|---|---|
| [`Properties/`](Properties/README.md) | Publish profile (self-contained win-x64) |

## Relationships

- **Project:** [`TranslationService.csproj`](TranslationService.csproj)
- **Builds on:** [SysWeaver.AI.Google](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.Google/README.md), [SysWeaver.AI.LlmTranslator](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.LlmTranslator/README.md), [SysWeaver.AI.OpenAI](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.AI.OpenAI/README.md), [SysWeaver.HttpServer.ExploreModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.ExploreModule/README.md), [SysWeaver.HttpServer.IconModule](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.HttpServer.IconModule/README.md), [SysWeaver.MicroService.Auth](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Auth/README.md), [SysWeaver.MicroService.Edit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Edit/README.md), [SysWeaver.MicroService.HttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.HttpServer/README.md), [SysWeaver.MicroService.MySqlAudit](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.MySqlAudit/README.md), [SysWeaver.MicroService.NetHttpServer](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.NetHttpServer/README.md), [SysWeaver.MicroService.TranslationDbCache](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.TranslationDbCache/README.md), [SysWeaver.MicroService.Translation](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroService.Translation/README.md), [SysWeaver.MicroServices.Log](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.Log/README.md), [SysWeaver.MicroServices.ServiceManager](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.MicroServices.ServiceManager/README.md), [SysWeaver.OsServices.ServiceHostFactoryWin32NT](https://github.com/dosh1974/SysWeaver/blob/main/Platform/SysWeaver.OsServices.ServiceHostFactoryWin32NT/README.md), [SysWeaver.OsServices](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.OsServices/README.md), [SysWeaver.Security.Acme](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Security.Acme/README.md), [SysWeaver.Serialization.SwJson](https://github.com/dosh1974/SysWeaver/blob/main/Serialization/SysWeaver.Serialization.SwJson/README.md), [SysWeaver.Tor](https://github.com/dosh1974/SysWeaver/blob/main/SysWeaver.Tor/README.md)
