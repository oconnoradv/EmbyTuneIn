# Release evidence

Keep the completed record in an appropriately protected evidence store. Do
not commit credentials, private logs, sensitive customer data, or confidential
source to this repository. Evidence must be accessible to authorized reviewers
and retained according to the product's policy.

## Release scope

- Product / release version:
- Source commit and working-tree state:
- Release artifacts and checksums:
- Shared baseline source commit:
- .NET release metadata source and check date, if applicable:
- Supported environments and test environment versions:
- Actual Emby Server, runtime, OS and platform versions/support status:
- Planned versus implemented features and assumed external protections:
- Automated, mock, manual, and live-host coverage; untested limits:
- Selected profiles and non-applicable profiles with rationale:
- Reviewer(s) / release owner:
- Review date:

## Check record

Create one entry for every applicable baseline/profile check and every N/A:

- Check ID and title:
- Result: Pass / Fail / N/A:
- Rationale, scope, limitations, and findings:
- Evidence reference and outcome:
- Tool/manual method, version, and date:
- Advisory source and data date; scan scope and exclusions:
- Exception, if any: risk, mitigation, owner, approver, approval date, expiry:

When a scan fails or cannot be run, record the failure, reason, and gap; do not
mark it N/A solely because tooling, access, or time was unavailable. For each
vulnerability, record the affected component/version, advisory or CVE,
applicability, remediation or exception, and rescan evidence without including
secret values.

## Release decision

- Open failures and exceptions, with owner and expiry:
- Accepted residual risks and mitigations:
- Release decision and rationale:
- Decision maker and date:
- Evidence retention location:
