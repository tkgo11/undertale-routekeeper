<p align="center">
  <img src="docs/images/routekeeper-banner.svg" alt="ROUTEKEEPER — Choose your route" width="760">
</p>

<h3 align="center">An unofficial route-guidance mod for UNDERTALE</h3>

<p align="center">
  <a href="https://github.com/tkgo11/undertale-routekeeper/releases"><img alt="Downloads" src="https://img.shields.io/badge/Download-Public%20beta-ffd34d?style=for-the-badge"></a>
  <a href="https://github.com/tkgo11/undertale-routekeeper/actions/workflows/ci.yml"><img alt="Build and test" src="https://github.com/tkgo11/undertale-routekeeper/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <img alt="Windows 10 or 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-555">
</p>

<p align="center">
  <a href="#getting-started">Getting started</a> ·
  <a href="#features">Features</a> ·
  <a href="docs/beta-tester.md">User guide</a> ·
  <a href="https://github.com/tkgo11/undertale-routekeeper/issues">Issues</a> ·
  <a href="README.ko.md">한국어</a>
</p>

ROUTEKEEPER adds in-game objectives, route progress and optional decision warnings
to UNDERTALE. Choose a route to pursue, see what remains to do, and play the game
yourself. The Windows beta launcher prepares a separate game copy and provides
human-controlled testing and guarded local save recovery.

> [!IMPORTANT]
> Experimental beta. The owner reports successful manual testing, but the exact
> tested build and scenario coverage are not documented. The current authentic
> profile remains InspectedOnly; stable gameplay compatibility and Steam account
> restoration are not certified. Some operations intentionally refuse to run.

## Features

- Guidance for five ending families, including 18 specific Neutral targets and Any.
- True Pacifist Stay/Leave variants, route objectives and progress tracking.
- Four guidance modes: Off, Passive, Active and experimental scoped Forced.
- Compact pixel-style HUD and in-game menus; English and Korean.
- Separate-copy preparation, explicit launch consent and guarded local recovery.
- Local beta checklists, screenshot review and optional offline reports.

These are implemented features, not a guarantee that every route or ending works.
Forced mode does not guarantee an ending or rewrite EXP, survival or permanent history.

## Getting started

**Requirements:** Windows 10/11 x64, a legitimate UNDERTALE installation and
ordinary user permissions. A complete portable bundle includes Python, compiler
and runtime dependencies; no developer SDK is required.

1. Open [Releases](https://github.com/tkgo11/undertale-routekeeper/releases).
2. Download `routekeeper-beta-win-x64.zip` from a published public beta. If none
   is listed, a public download is not yet available.
3. Verify the ZIP against the accompanying `SHA256SUMS.txt`, then extract the
   entire archive to a normal local folder.
4. Run `RouteKeeper.Beta.Windows.exe` and choose a language.
5. Read the [tester guide](docs/beta-tester.md), create a session, check packaged
   prerequisites and prepare a new verified separate copy. Follow the in-app
   disclosures and guards for any authorized launch.

Do not launch from inside the ZIP, bypass an unsupported-build refusal, or disable
Windows security protections. Unsigned beta builds may trigger trust prompts.

## In-game guidance

| Mode | Purpose |
| --- | --- |
| Off | Disable guidance. |
| Passive | Observe route information. |
| Active | Follow objectives and receive decision guidance. |
| Forced | Experimental scoped pre-decision protections; not an ending guarantee. |

The native menu uses F10 and normal game navigation. See [UI and offline previews](docs/ui-fonts.md)
for layout details and [route rules](docs/route-rules.md) for spoiler-sensitive logic.
The banner above is original project artwork, not a gameplay screenshot.

## Compatibility and save safety

| Area | Status |
| --- | --- |
| Desktop beta | Windows 10/11 x64 |
| Game input | Exact inspected Windows Steam build only; experimental preparation |
| Normal in-place installer / legacy Run | Blocked pending runtime verification |
| macOS / Linux desktop | Not supported by this beta |
| Steam account history / Cloud | Not restored by local recovery |

Keep Steam Cloud disabled and follow the documented offline preparation and
consent procedure. Unknown builds or modified inputs may refuse. If recovery is
blocked, preserve the private workspace and backups. Do not delete files or
manually launch a copy to bypass a refusal.

[Compatibility details](docs/compatibility.md) · [Steam safety](docs/steam-safety.md) ·
[Privacy](docs/private-data.md)

## FAQ

**Does this include UNDERTALE?** No. You need your own legitimate copy.
Original/patched game data and personal saves are not part of the public package.

**Does it play for me?** No. The human-guided beta sends no game inputs.

**Is the mod guaranteed to reach every ending?** No. The beta has scoped and
unverified paths; permanent history and account changes are not guaranteed reversible.

**Where can I report a bug?** Use [GitHub Issues](https://github.com/tkgo11/undertale-routekeeper/issues).
Include the version, steps and sanitized observations, not saves or game files.

## Development

- [Developer overview and build commands](DEVELOPMENT.md)
- [Contributing](CONTRIBUTING.md) · [Translations](locales/README.md)
- [Implementation readiness](docs/beta-readiness.md) · [Progress](docs/PROGRESS.md) · [Test evidence](docs/test-results.md)

## Credits and notices

UNDERTALE was created by Toby Fox. ROUTEKEEPER is an unofficial fan project and
is not affiliated with or endorsed by the original creator.
The beta uses [UndertaleModTool](https://github.com/UnderminersTeam/UndertaleModTool)
and the [Galmuri](https://github.com/quiple/galmuri) font. Third-party notices
are in [licenses/](licenses/) and [font license](integration/assets/FONT-LICENSE.txt).
No separate project-wide license has been declared here; third-party licenses
apply to their respective components.
