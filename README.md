# CleanUSB

Free and open-source Windows installation media preparation tool, developed by STARMEET. The goal is to create a customizable Windows 11 USB with current optional software and safe browser migration.

**Status: 0.2.0 preview — not a bootable USB creator yet.** The current version prepares a local workspace only. No disk is formatted, no application installed, no Windows setting changed and no browser credential accessed.

## Available in this preview

- Windows desktop interface (C# / WPF / .NET 10), in French.
- Seven optional applications: VLC, Discord, Steam, Chrome, Firefox, Opera and Brave.
- Export of a versioned JSON profile with the selected Windows and Chrome migration preferences.
- Read-only SHA-256 calculation for a user-supplied Windows ISO.
- Local preparation folder, with renewed WinGet catalog and installer downloads; WinGet manifest hash verification plus Authenticode validation and SHA-256 reports. Errors are shown, never ignored.
- No telemetry, admin elevation or automatic credential access.

The download catalog, installer signatures and desktop behavior still require Windows integration tests. A signature marked Valid is not an independent publisher allowlist; it is an additional check alongside the exact WinGet ID and package hash.

## Download / téléchargement

- [GitHub Releases](https://github.com/STARMEET/CleanUSB/releases) — stable releases will appear here only after testing.
- [GitHub Actions](https://github.com/STARMEET/CleanUSB/actions) — preview build artifacts after successful Windows CI.
- [Guide utilisateur (FR)](docs/USER-GUIDE.fr.md)
- [Architecture et feuille de route (FR)](docs/ROADMAP.fr.md)
- [Politique de confidentialité](PRIVACY.md)
- [Politique de sécurité](SECURITY.md)
- [Contribuer](CONTRIBUTING.md)
- [Signature et publication](docs/SIGNING.md)

Preview executables are unsigned unless explicitly announced otherwise. Do not disable Windows security to run them. Use a disposable Windows VM for testing. The project is not affiliated with Microsoft, Google or the other software vendors.

## Build from source

On a Windows computer with the .NET 10 SDK:

```powershell
dotnet run --project tests/CleanUSB.Tests
dotnet publish src/CleanUSB/CleanUSB.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o artifacts
```

The repository does not redistribute Windows ISO files or third-party installers. See [LICENSE](LICENSE) (MIT).
