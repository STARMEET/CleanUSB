# Contributing to CleanUSB

Contributions are welcome under MIT. Start with a GitHub issue for behavior changes; use a feature branch and a pull request. Keep changes small, reproducible, and document risks. Do not include real credentials, personal profiles, Windows ISOs, vendor binaries or generated installer caches.

## Development
Install .NET 10 SDK on Windows. Run:
```powershell
dotnet run --project tests/CleanUSB.Tests
dotnet build src/CleanUSB/CleanUSB.csproj -c Release
```

Tests use synthetic data only. Document manual Windows VM verification and expected/actual results. Write automated regression tests for core logic. New packages need independently verified source URL, package ID, publisher, supported architecture and install behavior. Never use hash-bypass or certificate-trust changes.

## Review
Security-sensitive changes (disk I/O, installation, browser migration, signing) need additional review and test evidence. State limitations honestly. No automatic release on ordinary pull requests.
