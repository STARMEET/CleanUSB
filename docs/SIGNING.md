# Signing and release policy (draft)

CleanUSB is designed to preserve Windows security settings. A private self-signed certificate is not a public trust solution. No recognized code-signing certificate has been issued to this project, and the preview CI never reports a build as signed.

## Target
Apply for [SignPath Foundation](https://signpath.org/) when the project meets its [eligibility and code-signing terms](https://signpath.org/terms). A public MIT repository alone is insufficient; the project needs maintained and documented released software. Acceptance and schedule are not guaranteed.

- Maintainer / repository owner: STARMEET.
- Project source: https://github.com/STARMEET/CleanUSB
- Only build and sign CleanUSB's own approved artifacts; do not re-sign vendor installers.
- Document user-facing system changes and uninstallation. Preserve Windows security.
- Review dependencies, lock and pin build inputs before requesting production signing.
- Protect release branches and require reviewed changes; enable 2FA on maintainer accounts.
- After acceptance, configure signing integration per SignPath's current documentation with scoped credentials stored only in GitHub encrypted secrets, never committed.
- Verify signatures and published SHA-256 hashes after signing. No automatic self-signed certificate trust installation.

## Current pipeline
Build and test on Windows-hosted CI; store a self-contained win-x64 preview artifact and SHA-256 file. A push of a v-prefixed tag can publish a clearly labeled unsigned prerelease, never a stable release. Do not tag an untested build as stable. A separate approved signing pipeline is still needed.

## Release checklist
- [ ] Core CI green and source reviewed.
- [ ] Windows VM interface and installer acquisition tests pass.
- [ ] Media safety tests and supported Windows versions documented (before releasing a USB writer).
- [ ] Migration privacy and security checks pass (before releasing migration).
- [ ] Version, changelog, license, privacy policy and limitations published.
- [ ] Build provenance, dependency versions and checksums recorded.
- [ ] SignPath acceptance and signed artifact verification (if claiming signature).
