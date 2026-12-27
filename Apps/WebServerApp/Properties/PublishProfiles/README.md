# PublishProfiles

[⬆ Properties](../README.md)

> The folder publish profile of WebServerApp, producing a self-contained **win-x64** build.

| | |
|---|---|
| **Project** | [WebServerApp](../../README.md) |
| **Kind** | Publish profiles |

## Purpose

Used by `dotnet publish -f net11.0-windows -p:PublishProfile=<name>` (the project has several target frameworks, so `-f` is required), the Visual Studio publish dialog or `Build_All.bat` in the repository root (which publishes the `FolderProfile` of every project, the applications in `Apps` included) to produce a ready to deploy folder (the .NET runtime included; the WebView2 runtime of the OS is used). ReadyToRun compilation is enabled in [`WebServerApp.csproj`](../../WebServerApp.csproj).

## Contents

| Item | Description |
|---|---|
| [`FolderProfile.pubxml`](FolderProfile.pubxml) | Release, `net11.0-windows`, self-contained `win-x64`, not single file, not trimmed; output to `bin\publish\win-x64` |

## Relationships

- **Part of:** [WebServerApp](../../README.md)
