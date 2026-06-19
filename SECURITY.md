# Security Policy

## Supported versions

Marginalia is pre-1.0. Security fixes are applied to the latest released version on NuGet.

| Version | Supported |
| ------- | --------- |
| Latest  | ✅        |
| Older   | ❌        |

## Reporting a vulnerability

Please **do not** open a public issue for security problems.

Instead, report vulnerabilities privately to **quinntynebrown@gmail.com**, or use GitHub's
[private vulnerability reporting](https://docs.github.com/code-security/security-advisories/guidance-on-reporting-and-writing-information-about-vulnerabilities/privately-reporting-a-security-vulnerability)
on the repository.

Please include:

- A description of the issue and its impact.
- Steps to reproduce or a proof of concept.
- Any suggested remediation.

You can expect an acknowledgement within a few business days and an update on the fix
timeline once the report is triaged.

## Scope notes

Marginalia runs locally and:

- reads `.cs` files under the path you give it,
- writes a Markdown file to the location you choose,
- shells out to your platform's clipboard utility (`clip`, `pbcopy`, `wl-copy`/`xclip`/`xsel`),
- launches the `code` command to open the result.

It does not execute the code it scans, make network calls, or transmit your source
anywhere. Reports about these boundaries being crossed are especially welcome.
