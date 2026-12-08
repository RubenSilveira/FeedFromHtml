# FeedFromHtml

Server application that scrapes online web pages and serves them as RSS feeds.

These are very early releases, so only the bare minimum works.

## Installation

No installation package is provided. Build and deploy at will.

## Requirements

- .NET 10.0:
	- .NET Runtime;
	- ASP.NET Core Runtime.

## Development / Build

Developed on Windows-x86-64 using Visual Studio Code.

Setup your build environment:

```cmd
REM Install .NET Framework 10 SDK and default NuGet source
winget install Microsoft.DotNet.SDK.10
dotnet nuget add source https://api.nuget.org/v3/index.json --name nuget.org
dotnet nuget enable source nuget.org

REM Install the IDE plus extensions (.NET Install Tool, C# and C# Dev Kit)
winget install Microsoft.VisualStudioCode
code --install-extension ms-dotnettools.vscode-dotnet-runtime
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit

REM Install source control and get the sources
winget install Git.Git
git clone https://github.com/RubenSilveira/FeedFromHtml.git

REM Start VS Code
code ./FeedFromHtml/
```

Dependencies:
- [HtmlAgilityPack](https://html-agility-pack.net);
- [Serilog](https://serilog.net).

OCI pre-packaging task provided - for registry-less build & run on the server. Currently running on Linux-ARM64 via unprivileged Podman systemd service.

## To Do
- Config from database;
- Scheduled refresh to database;
- Serve from database;
- In-memory and HTTP caching;
- Follow links and enrich items (date/time, content/media, etc.);
- Full-featured frontend.

## License

Published under [The MIT License](https://github.com/RubenSilveira/FeedFromHtml/blob/main/LICENSE).

## Changelog

### v5 (2026-12-08)
	Features:
	- Global: Adopted Serilog
	- Build: Added OCI pre-packaging task
	Updates:
	- HtmlAgilityPack version bumped to 1.13.1

### v4 (2026-04-11)
	Bugs:
	- Feeds: Corrected sample feed source mapping
	Updates:
	- .NET version bumped to 10.0
	- HtmlAgilityPack version bumped to 1.12.4

### v3 (2025-03-09)
	Bugs:
	- RSS: Correctly decode HTML entities
	Updates:
	- HtmlAgilityPack version bumped to 1.11.74

### v2 (2023-12-06)
	Features:
	- RSS: Added rel=self for improved compatibility
	- Frontend: Minimal initial version with feed directory
	- Frontend: Available feeds advertised as meta tags

### v1 (2023-12-02)
	Features:
	- RSS: Initial version.