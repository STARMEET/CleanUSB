# Security policy

CleanUSB 0.2.0 is a development preview and is not recommended as a production Windows installation tool. No supported stable version exists yet.

Report vulnerabilities using GitHub private vulnerability reporting if enabled on this repository. Do not publish a working exploit, credentials or sensitive logs in public issues. If private reporting is unavailable, create a brief nonsensitive issue asking the maintainer to establish a private channel. No guaranteed response time is offered.

Security invariants:
- Never bypass TPM, Secure Boot, BitLocker, Defender or application-control mechanisms.
- Do not silently erase disks or execute downloaded software.
- Do not skip cryptographic hash validation or trust unsigned code automatically.
- Never access browser credential stores or cookies; only supported user-authorized export/import.
- Review public releases and use isolated Windows VMs for testing.
