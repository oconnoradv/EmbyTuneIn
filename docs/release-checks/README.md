# EmbyTuneIn release-check automation

This is a reviewed consumer copy of the shared `project-release-checks`
baseline and automation at commit `26964554e8953ce5f6d16a61820839c60d10c196`.
The source repository is private, so this public repository vendors the
relevant automation rather than calling a private reusable workflow. This copy
does not auto-update; review and record any future source revision before
adopting it.

## Automated scope

- `.github/workflows/release-checks.yml` runs for pushes, pull requests, and
  manual dispatch. The secret job scans fetched Git history and working-tree
  files using Gitleaks v8.30.1 from the pinned release asset and verifies its
  SHA-256 before execution. Findings are redacted; a scan failure is not a
  clean result.
- `automation/dotnet-support.ps1` checks the SDK and each solution/project
  reference target against Microsoft's current .NET release metadata and fails
  when it cannot establish that the channel is supported. It requires the
  latest stable SDK for its channel. `netstandard2.0` is treated as an API
  contract rather than a runtime.
- `automation/dotnet-audit.ps1` restores the solution with NuGet auditing
  enabled for direct and transitive packages at all severities. The explicit
  `NuGet.Config` clears inherited audit sources and uses nuget.org. Restore or
  audit errors fail the check. The workflow then builds Release and runs the
  backend tests. A separate dashboard job runs the browser-script regression
  tests on Node.js 24.
- `automation/tests/dotnet-audit.tests.ps1` tests the audit helper's guards
  using a fake `dotnet` command; it does not replace a real restore/audit.
- `automation/tests/dotnet-support.tests.ps1` tests supported and unsupported
  SDK/target-framework cases, transitive project references, and fail-closed
  behavior using mocked metadata and `dotnet` responses.

The Gitleaks job scans the checked-out Git history and current worktree, not
external release archives, other branches not fetched, Emby Server, FFmpeg, or
the host operating system. Review exclusions and findings. It is not a
credential-rotation mechanism. NuGet auditing does not cover host/runtime,
non-NuGet, vendored, or independently installed components.

## Runtime targets and manual checks

The plugin remains `netstandard2.0` for its Emby compatibility contract. The
test project is separate and now targets .NET 10 LTS; .NET 8 reached end of
support on November 10, 2026. This test-target update does not change the
plugin's target or assert that Emby Server runs on .NET 10. See Microsoft's
[.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).

The support helper consumes Microsoft's release metadata as an indicator for
SDK and target-framework channel support. It does not verify installed patch
levels or supported OS/platform combinations, Emby Server's supported host
matrix, or the runtime actually used by a deployed server. Record those
separately using the checklist and evidence template; an API-standard target
does not prove a host-runtime deployment is supported.

Automation does not establish Emby policy compliance, NIST/CISA conformance,
or WCAG conformance. For each release, complete the manual and scope-specific
checks in the [README pre-release checklist](../../README.md#pre-release-checks),
including Emby host compatibility and installation, rollback, authorization,
privacy, accessibility, external dependencies, and review of the actual
distribution archive. Record evidence with the
[release evidence template](evidence-template.md). Do not store real release
evidence, credentials, private logs, or customer data in this repository.
