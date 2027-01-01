# Verification evidence

## Watchdog stop and evidence polling race hardening — 2027-01-01 UTC

- **FAIL (reproduced before fix)** — mocked `Process.stop()` contract: when
  `TerminateProcess` returned `ERROR_ACCESS_DENIED` for an owned process that had
  just exited, the old code raised instead of accepting the completed stop.
- **PASS** — `python tools/test_watchdog_contract.py`: nine portable mocked
  contracts, including exit between the liveness check and the request, refusal
  for a still-alive access denial, and refusal for other termination errors.
- **PASS** — `python tools/test_source_encoding.py`, `python tools/audit_inventory.py`
  and `python tools/test_audit_inventory.py`.
- **NOT_RUN** — native Windows `python tools/runtime/test-watchdog.py` (21 tests
  skipped on this host): the evidence polling change is exercised only there.
  Authentic game, Steam and gameplay execution remain NOT_RUN.

## Runtime locale fallback — 2026-12-12 UTC

PASS: synthetic Core tests exercise deterministic English fallback, unknown locale
selection, partial translations, placeholder mismatches and malformed catalogs.
PASS: compiled locale migration and language-independent policy checks. Translation
completeness remains a separate build-time gate. Authentic game execution and
rendering are NOT_RUN; these synthetic checks do not establish gameplay behavior.

## Intermediate Genocide transition snapshots — 2026-12-10 UTC

- **FAIL (reproduction on main `cf064de`)** — with the new regression alone, 39 of
  40 Core checks passed. At 19 settled Ruins kills, the intermediate witness
  produced no `quota_ruins` objective. The detailed objective should report one
  remaining kill.
- **PASS (offline source model)** — all four quota boundaries, Toriel contributing
  the twentieth Ruins kill, Snowdin at 15 plus a pending mixed-encounter kill,
  the final Snowdrake actor observation at the quota, and pending versus settled NEO
  counts are covered. An early NEO kill at 39 stays abandoned after settling to 40.
  A quota-met NEO kill leads to Sans, whose defeat advances the throne objective
  and raises modeled EXP to 99999 without increasing kills. Both history variants
  exercise status, objective ID, localized text and progress parity.
- **PASS (Release build and Linux CI checks)** — zero warnings/errors.
  Core 41, Decisions 89, Audit 9,325, Neutral 60, History 17, Tool 64, Saves 11
  and Beta 280. The 25 Linux CI Python lint, test and generated UI/font commands
  passed with the localization contributor E2E enabled. Synthetic G3M delta
  encode/decode and the shared UI check (696 comparisons) passed.
- **PASS (generated sources)** — the official Core generator produced
  byte-identical native route files. Neutral, Decisions, localization, UI and
  font freshness checks passed. The original-derived golden file is unchanged.
- **PASS (tool packaging)** — self-contained tool packages built for linux-x64,
  win-x64, osx-arm64 and osx-x64 on Linux. The self-contained Windows Beta app
  cross-published successfully. Windows package construction smoke is NOT_RUN.
- **PASS (independent code review)** — the initial Snowdrake fixture tested
  the adapter's settled-at-quota predicate only. Review prompted a separate
  pending mixed-encounter fixture and separation from the successful route
  witness. The follow-up review checked the pending-entry invariants.
- **BLOCKED (authentic structural compilation and source re-extraction)** —
  the exact private `data.win` and original source dump are unavailable.
  Audit runs the checked-in original-derived expectations.
- **NOT_RUN** — Steam, UNDERTALE, original runner gameplay, Windows-native
  integration and macOS-native execution. The C#/GML comparison interprets
  selected adapter assignments and emitted guidance with test inputs. It does
  not execute GameMaker, validate combat/RNG or infer ordinary XP, LV or plot.
  Save-safety and permanent-history protections and InspectedOnly remain in force.

## Human-guided beta implementation — 2026-11-04 UTC

Initial HEAD `e6cfaeb3281244961023ae19bd4af1e636395de1`. Current source is identified
by the commit containing this record. Implementation is connected; merge readiness
awaits the exact committed candidate's inventory and hosted CI gates. This is not
full gameplay certification. See [beta-readiness.md](beta-readiness.md) and the
[English/한국어 tester guide](beta-tester.md).

The portable Beta library and bilingual Windows WPF app include82 versioned
scenarios/434 source-grounded steps; six independent outcomes per step; immutable
local revisions, corruption refusal and explicit interrupted-publication recovery;
scenario-specific high-risk authorization; issue revision history; reviewed PNGs
with opaque rectangle redaction; consented Windows/display/DPI metadata; seven
separate coverage fields; cross-session comparable human results; and offline
redacted JSON/HTML/CSV reports. Human PASS never becomes independent PASS.

Native preparation verifies all219 installed-game files, preserves the registered
installation, builds a separate exact candidate and seals the helper/source set.
The physical child controller reuses existing Steam/process/file/network/cache,
backup/fence/restoration and independent-watchdog guards. Human game actions are
never automated. Fresh scope/nonce/typed consent, mandatory private backup/native
fixture disclosure and separate optional game-capture consent remain required.
Prior owned trial saves can be copied into a fresh transaction only after the
same checklist/build/case/configuration, restored journal, personal baseline,
archive/stop fence and sealed result are verified. Known permanent-history files
refuse continuation. A shared account lease and durable active-journal marker
prevent concurrent workspaces or a crashed trial being adopted as personal state.
Native summaries contain whitelisted process observations only; raw paths, saves,
fixture/game pixels and diagnostics stay in private storage. Account history is
never restored. Historical receipts are observations at their timestamps.

Local checks (Linux; SDK10.0.402, pinned Pillow11.3.0/pyflakes3.4.0, PowerShell7):

- Release solution build:0 warnings/errors. Existing C#280 checks plus280 Beta
  contracts PASS;9325 separately counted original-derived golden/model assertions
  PASS. The actual PowerShell sanitized summary passes the strict C# parser.
- Python discovery:264 tests,262 passed and2 skipped (opt-in contributor workflow
  and real Windows module isolation). The contributor workflow is run separately
  with `ROUTEKEEPER_LOCALE_E2E=1`; no Windows result is inferred from Linux.
- Source/localization/font/UI generation and adapter verification PASS. Synthetic
  G3M delta encode/decode, deterministic archive and private-input refusal PASS.
- New human protocol/filesystem suite54 PASS, including real two-process file
  exclusion, retained crash marker, owned continuation, privacy projection,
  capture-stop and natural-exit races. Shared recovery101, probe cleanup61,
  session paths20, Steam identity9, acquisition27 and direction67 PASS. Synthetic
  E2E has147 OFFLINE_PASS records with native NTFS cleanup explicitly NOT_RUN.
- Authentic local compile/serialize/reload/resource preservation, accepted control
  and7 metadata-corruption refusals PASS. Genuine patch path checks now require a
  positive compile/reload before the3 exact refusal cases; all PASS. Current
  candidate remains `6b7f0fc69c0ffe7369d7145e6371a4619dfdce63f9b2b2fae9b5c9470c17708f`.
  Source links/hashes and private preview checks retain their scoped evidence.
- Fresh self-contained win-x64 publish and official cached dependency bundle
  PASS:750 dependency/source/notice files. Full1314-file directory and actual hosted ZIP policy/hash
  validation PASS. Hosted Windows construction, packaged helpers and native
  disposable guardian/NTFS fixtures PASS. Interactive acceptance remains NOT_RUN.

Confirmed audit repairs include repeated route-model transitions, CLI corrupt-data
error handling, native child exit propagation, baseline certificate normalization,
watchdog termination after receipt failures, bounded/link-safe tool outputs,
nonblocking special-file refusal, export path positive controls, screenshot
payload canonicalization, session publication integrity and native cross-component
lifecycle/consent/privacy/concurrency defects. Unsafe legacy mutating entrypoints
are retired before side effects; shared transaction helpers remain maintained.

Independent source audits and scoped rereviews are reconciled in ignored
`.research/independent-audit`; refreshed inventory hashes are inspection records,
not runtime proof. The first hosted candidate passed Linux, but macOS exposed a system-temp alias in a preview fixture and Windows PowerShell5.1 exposed spacing-dependent negative-fixture mutation. Both fixtures are corrected without changing production guards; the new head must pass hosted CI. Current GitHub `main` is unprotected and has no rulesets. All8
review threads were fetched with pagination, dispositioned against actual
source/tests and resolved. Qlty's success context still reports92 blocking issues; its
detail URL redirects to login, so inaccessible findings cannot be claimed resolved.

Repository visibility remains PUBLIC by the owner's explicit instruction. The
private draft game-input release stays private; no saves were downloaded, no game
assets or private runtime evidence enter tracked source/package artifacts. No
Steam/game was run in Cloud. Hosted Windows/PowerShell5.1/7 engineering checks now PASS. Interactive desktop,
new human playthroughs, combat/Forced side effects and endings remain NOT_RUN here.
Earlier limited native UI evidence is preserved as historical documentation, not
independently repeated. No compatibility promotion or public release is authorized.

Hosted source9a105da passed all4 OS jobs in push run41813553745 and PR run41813978334.
Public authentic jobs were intentionally skipped. Windows has21 actual harmless
Python guardian cases,12 PowerShell guardian checks per shell,52 human protocol
checks per shell and9 real NTFS scenarios per shell, plus actual packaged helpers
and WPF STA construction/redaction/history smoke. The hosted1314-file inner ZIP
was independently downloaded, digest-checked and reverified; SHA256
`49aac2f8fe1c0275a18af397528dabe9bc721884fecbe6811ec74a0dad5b0c58`.
The final follow-up head still requires fresh CI before merge.
Human tasks and severity/traceability are in [beta-backlog.md](beta-backlog.md).

Final protocol reinspection found that PowerShell enumerates a one-item JSON root
array, erasing its container type. The human protocol now checks object framing
before conversion;54 local protocol checks include request/command array refusal.
Independent whitespace-object/empty/single/multiple-array/null reproductions and
21 E2E/source-pin contracts PASS. This helper change requires fresh preparation
seals and exact-head Windows5.1/7 checks before merge; old seals are not rewritten.

Sourceb1e64a4 passed all4 OS jobs in push41816160381 and PR41816167499, including
54 protocol cases under both Windows shells. A final WPF recovery correction now
keeps retained native references selectable after checklist deletion, independently
of Current session. It freezes asynchronous launch identity and refuses cross-
checklist imports. Independent source review, portable actual-reference lifecycle
regression and Release compile pass. Windows orphan-reference smoke assertions are
part of the new exact-head package gate; no actual Steam/game recovery is inferred.

## Native Windows continuation — 2026-10-29 KST

Current scope and reproduction: [windows-native-2026-10-29.md](windows-native-2026-10-29.md).
Starting HEADce5b52b; final delivery is the commit containing this section. Fresh
per-command logs/JSON/HTML are private at `.research/windows-20261029/verified-suite/`.
Final eligible command totals:63 PASS/0 FAIL/0 BLOCKED; Python221 PASS/0 FAIL/2
platform skips; standard C#274 checks plus9317 separately counted source/model
assertions. Both PS7 and PS5.1 generated fresh verified native non-game GUI receipts.
Read-only authentic Preflight is separately BLOCKED while Steam runs. The initial
combined54 PASS/7 FAIL/2 BLOCKED record is retained. Source hashes match the tested
staged code; final documentation/audit updates receive a separate validation.
The earlier focus-loss NativeTest refusal was preserved; the later fresh native
receipt passed at actual DPI192 with real key-down/up, capture, NTFS guards and
interrupted synthetic recovery. No official original/patched game was launched,
no personal save was used, and Steam account restoration remains UNVERIFIED.
Original golden byte drift on Windows was reproduced and fixed without changing
golden values. Historical TEMP/cleanup failures did not reproduce; controlled TEMP
failure/recovery and strict owned-cleanup regressions were executed separately.
The enabled localization contributor E2E exposed a bare-python child selecting
base Conda without Pillow; absolute sys.executable child commands repair this.
Prior totals/native NOT_RUN statements below describe earlier environments.

## Final offline evidence for the harness continuation

Starting remote4de09223acf2550b6a766f41c092ff47e60c3263. Fresh authenticated
Prepare at1300512 (after mandatory-contract pinning) passed the existing
compiler/serialization/reload/original-preservation pipeline and both exact220-file
copy inventories. verify-prepared passed again. Candidate remains63,195,750 bytes,
SHA2564457dbf421230c596df0d2c27754e8e94293c03c8e1106c6c1b07b9552f2c96c;
original b718f8223a5bb31979ffeed10be6140c857b882fc0d0462b89d6287ae38c81c7.
No original/patched executable or Steam was launched.

OFFLINE_PASS: Release0 warnings/errors;279 C# checks plus9317 source-derived/
bounded assertions; E2E21; native-contract11; screen51; archive14; localization37;
UI22; PowerShell52 synthetic/control/AST checks plus shared101 filesystem/recovery
checks; workflow2, private-validator6, encoding2, audit-inventory3 and Python lint.
Original golden generation and27 dispatch/115 original-source hashes passed.
The actual optimized Check, single-entry DryRun and public-Work Report commands
also passed. Synthetic local bytes were restored through the shared transaction;
reports honestly retain NEEDS_REVIEW and nativeGameplay NOT_RUN.

Evidence: ignored .research/e2e-hardening/{authentic-delivery,prepared-delivery-verified,
e2e-final,native-final,screen-final,ps-final,check-optimized-final}.log and
prepared-delivery/build-private.log. Private end-to-end reports are below
private-evidence/e2e-hardening-delivery. Earlier prepared-* directories are historical
and fail current control pins after source changes; never refresh old seals in place.

WORKSTREAM_A: PARTIAL for the full requested audit/failure matrix, despite the
confirmed routing/prerequisite/recovery/input defects being fixed. Native platform
faults, the complete cross-product of interruption/permission/disk-full/locking
conditions and abrupt-controller-death protection are not independently established.
WORKSTREAM_B: PARTIAL: real original/patched UI adapter and feedback pipeline exist,
but authentic reviewed bootstrap/movement contracts, GameMaker acceptance, loaded
bytecode identity and independent combat observers are absent. The original baseline
must be scoped-reviewed before patched comparison; missing evidence blocks it.
WINDOWS_NATIVE: NOT_RUN for the new native suite. GAMEPLAY_E2E: BLOCKED/NOT_RUN.
No compatibility promotion, account-isolation claim, merge or release approval.


## Current E2E hardening continuation

See [e2e-hardening.md](e2e-hardening.md) for the corrected Work/report resolver,
optimization-independent prerequisites, native UI contract adapter and explicit
scenario/evidence matrix. Owner-authorized policy v2 extends implementation beyond
the earlier original-only probe; default legacy Run stays NO-GO. Cloud started no
Steam/game. Native Windows and real gameplay verification remain NOT_RUN; combat,
Forced and endings remain blocked without independent observers/authentication and
appropriate safe starting states. Historical original-only descriptions below are
superseded implementation boundaries, never evidence of native success.


## Live-review and actual CI follow-up

Post-push macOS CI additionally exposed the same system-temp alias in the private
validator test fixture. Its owned root now resolves physically; a nested alias
regression runs the repeated-private-evidence flow. All6 synthetic private-validator
tests pass. Production reject_links remains unchanged. Five standalone RIDs
(win-x64, win-x86, linux-x64, osx-x64, osx-arm64), real synthetic G3M/xdelta roundtrip,
original golden generation and27 hook/115 source-hash audits also passed locally.


The fresh Codex finding4391165198 was independently reproduced against the shared
save transaction: interruption after trial archival left phase Restoring, but the
new wrapper compared the missing/returned-original tree to the trial fence and
refused legitimate recovery. Recovery now recognizes only independently verified
archived-trial plus original-snapshot states. Failure injection covers both archive
rename and returned-original/completion-fence gaps; tampered archives and unknown
new targets remain refused. This is synthetic local restoration evidence, not NTFS
power-loss or Steam account restoration proof.

Automatic push workflows actually executed and exposed three code/test failures;
they must not be described as billing-only failures. macOS fixtures now resolve
only their own system-temp root (production no-link guards unchanged). Windows
unpublished-lab cleanup makes only owned single-link read-only files writable and
preserves the primary validation error if cleanup fails. The PR merge checkout also
contained a newly added base-branch renovate.json absent from the old audit inventory;
base synchronization and explicit inspection address that drift without ignoring files.
No hosted workflow was manually rerun or billing setting changed.

OFFLINE_PASS: locale37 including disposable developer workflow; archive14;
PowerShell E2E43 including interrupted-restoration regressions; E2E Python16;
screen51; Python lint. Preparation pins now include shared runtime_lab.py and
screen_verify.py, so prior prepared seals cannot authorize the changed harness.
Fresh authentic preparation evidence and post-push checks are recorded below when
available. Native Windows/game/Steam execution remains NOT_RUN; no compatibility,
merge or release approval follows. Review threads are not automatically resolved.


Fresh authentic preparation at3bcf8ef04975f2c0718e2ddf7efd5d7a443d9cb1 passed
compile/serialize/reload/preservation and all220 original/copy inventory checks.
The prepared harness seal includes the recovery fix and both shared Python engines;
verify-prepared passed independently afterward. Private evidence is
.research/windows-e2e/prepared-reviewfix and authentic-reviewfix.log /
verified-reviewfix.log. Original b718f822 and candidate4457dbf4 hashes remain exactly
as recorded below; candidate size remains63,195,750. No runtime was started.
Current tracked inventory is214, including the unchanged owner-provided base
Renovate preset. Historical prepared-final evidence below predates this follow-up.

## Windows E2E orchestration continuation

See [windows-e2e.md](windows-e2e.md). New single-entry Check/Prepare/Preflight/
DryRun/NativeTest/Smoke/Resume/Recover/Report/Cleanup coordination reuses the existing
archive/builder, transaction, capture and screen-review implementations. The owner
separately authorized a guarded original-startup experiment; default Run stays NO-GO.
Smoke is deliberately an original-only process/window probe, not a complete native
baseline; patched/gameplay execution remains blocked without source-backed starting
state/input evidence. No Steam/game was launched in Cloud. Profile stays InspectedOnly.

Synthetic state-machine16 tests and screen51 tests cover finite original/mod branches,
input/focus/abort/crash/watchdog failures, review non-escalation, journal/result seals,
private reports and existing transaction integration. A new post-trial digest fence
refuses unknown changes before restoration. Window-targeted input and the harmless
native test window are implemented but real Windows behavior is NOT_RUN.



## Verified preparation evidence

The real Prepare pipeline passed using the authorized ZIP and the physical
UndertaleModCli0.9.2.0 executable, at code commit
3de8c3b8534d7007c5437fdcc6b5b890ea9f8ae1. It extracted/verified all220 original
files, built through the existing compiler/serialize/reload/preservation builder,
reverified both side copies and sealed the complete current harness identity.
`verify-prepared` passed again. An initial CLI symlink was correctly refused;
its failed unsealed lab was preserved, and no guard was disabled. An older valid
preparation was also deliberately refused after harness changes.

Original SHA256 b718f8223a5bb31979ffeed10be6140c857b882fc0d0462b89d6287ae38c81c7;
candidate63,195,750 bytes, SHA256
4457dbf421230c596df0d2c27754e8e94293c03c8e1106c6c1b07b9552f2c96c.
Runner remains c8c4191026bf5587a6fad120855b8b82ffb4fa0c3eaf10515be472ad84248e58.
No game-data source/font/UI/profile change was needed. InspectedOnly unchanged.
Private artifacts: .research/windows-e2e/prepared-final and its build-private.log;
reproducible logs: .research/windows-e2e/{python-final,screen-final,ps-final,
legacy-final,build-final,generated-final,verified-final,golden-final,hooks-final}.log.

OFFLINE_PASS: E2E16, screen51, new PowerShell37 AST/controlled-response/filesystem
checks plus shared101 recovery checks; Release0 warnings/errors; C#279 and9317
independent golden/bounded assertions; locale36, UI22, archive12, workflow2,
encoding2 and inventory3. Original-source golden and hook-source audits passed.
Single-entry DryRun also generated private JSON/HTML/visual review artifacts and
restored actual synthetic filesystem bytes at private-evidence/windows-e2e-delivery.
These checks do not establish native message delivery, capture, NTFS durability,
Steam account safety or actual gameplay. Full native scenarios remain PARTIAL.

## Deterministic screen verification — 2026-10-27 UTC

Continuation hardening: SHA pins must be strings (numeric coercion refused),
review requests bind their actual predecessor, reserved assertion IDs cannot be
borrowed across scenarios, and deterministic observers execute before visual work.
The capture helper hashes the selected process path as well as the expected path;
this is on-disk identity, not memory/loader proof. Live GitHub refresh found Codex
review usage exhausted (issue6440703383), with no additional inline code finding;
old two threads remain outdated/unresolved. Qlty success/92 blocking is not approval.

Continued from remote e48be94259c423661b0cc4e71312714d5ed53314. Implemented
[screen-verification.md](screen-verification.md): offline deterministic/file/config
checks, integer-scale normalization, masked exact/calibrated/structural/temporal
contracts, immutable evidence, deduplicated scoped review, offline HTML, explicit
sanitized local AI packets and existing-frame import. All eight smoke scenarios
have versioned required/missing-evidence contracts. Windows capture now writes
hash-bound geometry/focus/PID/DPI sidecars and reuses one interop implementation.
Capture/launch is not exercised; same-account NO-GO and InspectedOnly unchanged.

OFFLINE_PASS:48 new synthetic tests, Release build0 warnings/errors,279 standard
C# checks plus9317 audit assertions,22 UI groups, archive12, generated locale/
GML freshness, source/workflow/lint checks and101 PowerShell synthetic checks with
AST/interop compilation only. Real CLI demo:1-pixel review -> visual accepted ->
overall NEEDS_REVIEW due to unobservable native-font/gameplay evidence. Full command
and trust-boundary documentation is in the linked guide. No new gameplay, font,
locale text, hook, candidate binary or profile change; candidate4457dbf4 unchanged.


## Latest offline audit — 2026-10-27 UTC

Current evidence: [offline-audit-2026-10-27.md](offline-audit-2026-10-27.md).
Release0 warnings/errors;279 standard C# checks and9317 source-golden/bounded
assertions;36 localization/full developer-workflow tests,22 UI groups,393 glyphs,
696 emitted UI comparisons, archive12 and PowerShell101 synthetic checks. Authentic
compile/reload/preservation and four-RID packaging pass; candidate4457dbf4 is unchanged.
These are OFFLINE_PASS only. Runtime/native-platform results remain NOT_RUN; hosted
Actions budget and qlty login remain BLOCKED. Older dated totals below are historical.


## Localization validation (2026-10-27)

See [localization-validation.md](localization-validation.md) for the current scope,
commands, actual results and limits. The locale registry/catalogs now drive C# and
native GML, language paging/settings tags, glyph subsets and licensed font injection.
English/Korean237 keys;393 glyphs; contributor add/build tested without rule edits.
Candidate4457dbf4 replaces9abd0729 only as offline evidence; InspectedOnly and
Steam same-account NO-GO remain. No game/Steam launch, merge or release.


Updated 2026-10-27 (KST). Local host Debian13 x64, SDK10.0.402, UndertaleModCli0.9.2.0.
PASS applies only to the stated scope. Historical QEMU/Wine attempts reached Steam
bootstrap without a game room; this continuation did not start Steam or the game.
Current pre-runtime audit:9,314 original-golden/ordered-event assertions and271 C#
checks (38/60/87/17/62/7). See [code-audit.md](code-audit.md) for current commands,
results and limits; the dated continuation sections below are historical snapshots.
Same-account GAME smoke is code-disabled NO-GO; no game was executed.
Current additional regressions, exact commands and evidence boundaries are in
[non-runtime-status.md](non-runtime-status.md); prior counts below are historical.

| Scope | Result | Command / evidence |
|---|---|---|
| Release build | PASS | `dotnet build RouteKeeper.slnx -c Release` (0 warnings/errors) |
| Core | PASS | `dotnet run --project tests/RouteKeeper.Core.Tests -c Release`: 38 checks; 6,000 evaluator and 1,600 EN/KR/spoiler objective/progress comparisons |
| Neutral | PASS | `dotnet run --project tests/RouteKeeper.Neutral.Tests -c Release`: 60 checks; 10,000 classifier, 19,000 target and 5,000 modifier comparisons |
| Decisions | PASS | `dotnet run --project tests/RouteKeeper.Decisions.Tests -c Release`: 87 checks; 10,000 risk, 1,000 budget, 72 encounter/action, 200 item-escape and 80 ACT comparisons |
| History | PASS | `dotnet run --project tests/RouteKeeper.History.Tests -c Release`: 17 pure transition checks; no filesystem mutation |
| Installer/tool | PASS | `dotnet run --project tests/RouteKeeper.Tool.Tests -c Release`: 62 checks; backup/update/restore, refusal, recovery journal, discovery, executable headers, source-build gates |
| Saves | PASS | `dotnet run --project tests/RouteKeeper.Saves.Tests -c Release`: 7 synthetic checks; supplied saves previously read without byte changes |
| Generated source freshness | PASS | Core `--verify-native integration/gml`; Neutral `--verify-gml integration/gml`; Decisions `--verify-adapters integration/gml` |
| Font metadata | PASS | `python integration/generate_font.py --verify`; embedded glyph coverage/bounds; original font for English |
| Authentic generation/reload | PASS | `python tools/validate-authentic.py --input private-data/data.win --cli /path/to/UndertaleModCli`; original overwrite/modified input rejected |
| Authentic original preservation | PASS | 6,245 non-hook code resources identical; original texture payloads, embedded audio, font glyphs and room/sprite/sound counts unchanged |
| Independent builder | PASS | `RouteKeeper.Tool build SOURCE NEW_OUTPUT CLI ASSET_ROOT`; compiler receives a disposable copy; compile/verify succeeds; same output hash at tested snapshot |
| Executable header parser | PASS | Synthetic PE/ELF/Mach-O cases plus four official compiler executables; not game provenance |
| Version diff | PASS | `ROUTEKEEPER_COMPARE=ORIGINAL UndertaleModCli load CANDIDATE -s integration/compare.csx`; code/event signature diff only |
| Virtual display / alternative VM | PASS / BLOCKED | Xvfb and Mesa OpenGL4.6 context created; OpenGM built; authentic conversion stops at missing abc_123_a.ogg before mod gameplay |
| Official startup / UI / controls | BLOCKED | Official runner supplied; isolated SteamAPI_InitSafe/mainwindow bootstrap failure |
| Battles, transitions, warnings, Forced outcomes | NOT_RUN | Source policies/compilation tested; actual gameplay scenarios not executed |
| Actual saves/RESET/endings/history invariance | NOT_RUN | Static/pure/read-only tests do not establish runtime safety |
| Authentic installation / power loss | NOT_RUN | VerifiedPatch approval absent; synthetic transactions only |

Actions run [40114230381](https://github.com/tkgo11/undertale-routekeeper/actions/runs/40114230381) at 113d922 passed all eight jobs (four synthetic/package and four private authentic structural). Later source changes require their own CI result. Expanded cross-platform runs are tracked on PR #1. The earlier foundation run
40087764774 is not substituted for new commits. No private data/source is uploaded
as an ordinary Actions artifact. Outputs and compiler diagnostics stay ignored.

## Historical UI/font/guard/package expansion

- PASS: 249 C# checks (Core38/Neutral60/Decisions80/History17/Tool47/Saves7).
- PASS: 17 offline UI/font groups with Pillow11.3.0; all warning states/languages,
  root/paged navigation, objective fit, counter clipping, binary alpha, baseline,
  source hash, overhang metadata and deterministic font generation.
- PASS: 686 additional emitted-GML navigation/localization cases. These are source-subset interpreters, not the game VM.
- PASS: actual G3M3.4.3 parser at pinned upstream commit accepts the generated config;
  real xdelta3.0.11 synthetic encode/decode, hash pins, deterministic ZIP, unverified
  profile/location/hash refusals and cleanup. No authentic G3M install/export.
- PASS: authentic GML compile/serialize/reload through the independent builder;
  74 binding/UI source signatures, observed native English advance/height metrics,
  all 6,246 non-hook originals and original resource payloads preserved.
- PASS: source/tool self-contained publish for linux-x64, win-x64, osx-arm64,
  osx-x64 on the local Linux host. Non-Linux executables were not executed.

CI diagnosis is now conclusive: GitHub check annotations for jobs120938565845 and
120938566054 state that jobs were not started because recent account payments
failed or the spending limit needs increasing. This explains empty steps/404 logs
on runs40116263118/40116432436. Hosted CI is BLOCKED by account billing, not evidence
of passing or failing repository code. No billing settings were changed or public
repository workaround used. New CI adds UI/font/source checks and a Linux synthetic
delta roundtrip; it still requires an eligible hosted runner.

Offline previews use real layout/current font assets; native English outlines are
privately exported from the supplied exact input. evidence.json marks them
OFFLINE_PREVIEW/gameplay NOT_RUN. At that historical snapshot no runner/startup/hardware input/battle/save/reload
or actual ending had executed. The later authorized Windows continuation below
supersedes the input/runtime availability statement.

Previous continuation candidate SHA-256 (superseded below):
901795bfaba57ca8c7a2c411c62c8baecf24d39d5bd9867e3ca12270fb4501c2
(63,122,022 bytes). The committed-source standalone Linux package built exactly
this hash and passed the G3M synthetic roundtrip with the actual current parser.
All four final tool executables have headers matching their target CPU; foreign
execution remains NOT_RUN. Previously inspected hosted runs40151265027 (PR) /40151261704 (push)
at5e6f8c6 have zero executed steps and the same billing/spending-limit annotation.

Preview PNGs now use the same canonical stored-DEFLATE writer as the font atlas,
with a deterministic sorted palette. The offline renderer reads the actual baked
atlas/TSV (and validated private native English glyphs), not a second rasterization.
Byte reproducibility and decoded pixel equality are tested. Gameplay objectives
no longer expose implementation assurances/file names; lasting RESET consequences
remain explained in player-facing terms. A Core regression covers this copy.

## Selectable call-goals and event-order continuation

- PASS: Release build, 249 C# checks, 17 Python UI groups; 684 emitted UI cases.
- PASS: 6,000 call-goal snapshots compare standalone status/EN/KR objectives plus
  integrated Neutral status; the prior 19,000 target / 5,000 modifier cases remain.
- PASS: 12,000 call-action decisions, 20,000 sequential warning FSM events,
  1,200 item classifier cases, 2,376 EXP/LV boundary cases, eight Snowdrake ACT
  cases, explicit one-use/cross-room/mode/target acknowledgements and both possible
  modal controller/player Step orders. Models/source contracts are offline only.
- PASS: generated Core/Neutral/Decisions/UI freshness and deterministic font assets;
  371 glyphs, binary alpha, unchanged approved baseline/cell style. All 19 warning
  messages and nine call-goal labels fit EN/KR offline screens.
- PASS: independent builder compiles/serializes/reloads the authentic original;
  source-pinned hooks, all 6,246 non-hook original code and original resource
  payloads remain preserved. Actual item-effect switch extraction matches every
  healing/armor classifier ID. Modified input/original overwrite are rejected.
  Candidate SHA256 `d3f841da5ec70a027def6071dedaba29a17b4a1db719bea0f17b643d94a45676`;
  size63,164,902. Registry remains InspectedOnly. The final standalone Linux
  package independently built the identical hash using its packaged sources.
- PASS: all four self-contained tool publishes on this Linux host; non-Linux
  executables were not run. Real synthetic G3M encode/decode/parser test rerun.
- BLOCKED: hosted Actions billing (no retries or billing changes this continuation).
- NOT_RUN: official runner, real event/input ordering, warnings/Forced outcomes,
  save/reload and actual ending playback. No new game inputs requested/downloaded.

Commands: AGENTS.md build/six suites, each generator freshness check,
`PYTHONPATH=.research/ui-deps python integration/ui/test_ui.py`,
`python tools/validate-authentic.py --input private-data/data.win --cli /path/to/UndertaleModCli --builder src/RouteKeeper.Tool/bin/Release/net10.0/RouteKeeper.Tool.dll`,
`dotnet publish src/RouteKeeper.Tool -c Release -r RID --self-contained true -p:PublishSingleFile=true`,
and `tools/test-g3m.py --tool TOOL --xdelta XDELTA --upstream PINNED_CHECKOUT`.
Private logs/candidates/native English previews stay ignored in .research/artifacts.

## Independent ending audit continuation

- PASS: build (0 warnings/errors), existing six suites249 checks plus Audit suite
  7,915 original-derived assertions. These expectations are not emitted by Core.
- PASS: original source slices generate1,728 Neutral selection/slot cases,
  53 sequential murder-stage boundary cases,24 EX rating cases,216 letter-gate
  cases,480 Snowman acquisition cases,25 final-intro cases and81 TRUE RESET
  INI write-set cases. Neutral inputs include counterfactual snapshots; this is
  selector coverage, not proof of reaching those snapshots through gameplay.
- PASS: explicit total/non-boss19/20/21 boundaries, Neutral decision effects,
  reserved boss-kill budgets, water/friendship deadlines and both controller/enemy
  event orders at the rating boundary. Existing randomized parity tests remain.
- PASS: all generated source freshness checks;17 offline UI groups, all20 warning
  states EN/KR;686 emitted UI cases. Pixel geometry/font family unchanged.
- PASS: authentic independent build/compile/serialize/reload,74 pinned source
  signatures,6,246 untouched original code resources and original media preserved;
  modified input and original overwrite rejected. Candidate SHA256
  `d0b470d6c2b3cc8e7748405f320d455e9847bd438b0fba172d23251f7b37d64d` (63,168,102 bytes).
- PASS: synthetic G3M parser/xdelta roundtrip; all four local publishes. The final
  Linux package independently builds the same candidate hash from packaged sources.
  Foreign OS execution remains NOT_RUN.
- BLOCKED: hosted billing; no hosted retries or billing modifications.
- NOT_RUN: official game execution, alarm/Draw/input ordering, battle balance,
  actual endings and file/history invariance under real saves/RESET. The new EX
  Forced adapter is experimental and requires gameplay regression before support.

Run `dotnet run --project tests/RouteKeeper.Audit.Tests -c Release` and the private
`tools/audit-endings.py ... --verify` command in AGENTS.md. Source hash evidence is
checked against authentic data by bindings.csx. Original source remains ignored.

## Authorized Windows runtime continuation

- OFFLINE_PASS: release422659795/asset674332045 ZIP size132054497 and pinned SHA256;
  safe inventory/extraction,220 per-file hashes, paired data unchanged; PE32/x86,
  runner version1.0.8.0, original menu1.08, supplied build4279148/depot391541.
- BLOCKED: original and final-patched official runner under QEMU-i38610.0.13,
  Wine10.0/Xvfb, network-off isolated containers. Both log SteamAPI_InitSafe failure,
  mainwindow creation failure and illegal instruction004D1820. No Steam API/DRM
  alteration or license bypass. Private screenshots/logs retained, no public upload.
- NOT_RUN: native Windows, mod initialization/UI/fonts/input/battles/modes,
  actual save/reload/resets/endings, hardware gamepad and audio playback.
- OFFLINE_PASS: Release build zero warnings/errors; Core38/Neutral60/Decisions82/
  History17/Tool55/Saves7 =259 checks; Audit8,564 original-golden/event-model
  assertions, including 100-cycle rating/Alarm/User11/attack-wrap scenarios.
- OFFLINE_PASS: archive6 groups; UI18 groups; generated Core/Neutral/Decisions/UI
  freshness, deterministic font coverage and source golden regeneration.
- OFFLINE_PASS:88 source signatures, authentic compile/serialize/reload,
  all6,246 untouched original code and media preserved; overwrite/modified input
  rejection. Current candidate `40d6785666582fff49ba3e481076a174f1722bb6bad365b8bdf13ccfafbf787b`,63,168,998 bytes.
- OFFLINE_PASS: four self-contained publishes; synthetic G3M/xdelta/parser roundtrip.
  No foreign executable was run. Known Windows profile stays InspectedOnly.
- OFFLINE_PASS: both Sandbox scripts parse under official PowerShell7.6.8; initial
  normal-account refusal tested on Linux. Windows calls/isolation are NOT_RUN.
- NOT_RUN: Windows Sandbox harness execution. Input lab read-only, evidence
  mapping writable, licensed Steam setup required, no automatic runtime PASS.
- BLOCKED: hosted Actions billing; no hosted reruns/settings changes.

Source-model CLI matrix:74 bounded witnesses/95 contradictions/2 UNKNOWN settings
(out of171 including Any). These are conditional source paths, not native victory,
RNG or complete movement proofs. Eighteen concrete Neutral variants have bounded
witnesses; compound LV1/Betrayed and LV1/high-kill Exile remain unproved. The unknown
level constraint is advisory in Forced, avoiding a potential trap.

Audio inventory finds212 external files and four additional stream-flag resources
with nonempty embedded references. Their external/embedded resolution is NOT_RUN;
UTMT permits arbitrary embedded references for stream entries, so presence alone
is not claimed to resolve them. No additional files were requested or assumed missing.
See runtime-validation.md for reproducible commands, exact identities and cleanup.


## Optional encounters / scheduler / Windows harness continuation

- OFFLINE_PASS: Release build0 warnings/errors; Core38/Neutral60/Decisions84/
  History17/Tool55/Saves7 =261 checks. Audit9,282 original-derived golden and ordered
  model assertions. Existing golden sections were unchanged; added Art Club576,
  repeated settlement108 and So Sorry11 Step/Alarm projections.
- OFFLINE_PASS: scoped LV1 enforcement for the proven type4 witness; pending EXP
  threshold1000 cases; same-room reload invalidation/current-state guard linkage;
  backtracking regional settlement and wrong-region/water deadline regressions.
- OFFLINE_PASS: UI19 groups,686 emitted navigation/localization cases, generated
  Core/Neutral/Decisions/UI freshness,381-glyph deterministic font verification.
  Approved pixel layout/Galmuri14 unchanged.
- OFFLINE_PASS:118 original source signatures plus actual event dispatch,
  inheritance and room-instance chain checks; authentic compile/serialize/reload,
  original overwrite/modified input refusal;6,245 non-hook originals and original
  media retained. Candidate6a49b85ce707596257e98e7ae6470e32a968ef666e127bb87701498c3a7d0beb,
  size63,169,126 bytes. InspectedOnly; current-candidate execution NOT_RUN.
- OFFLINE_PASS: archive7 groups including pinned full-inventory tamper rejection;
  all220 original files rehashed. PowerShell AST/guard tests, capture interop
  compilation without Windows API invocation, partial-copy rollback, duplicate cleanup/nested install/lost-marker refusal,
  pure same-case/cross-case/changed-client session checks,
  and private host staging/XML mapping with Sandbox dispatch MOCKED. No Steam/game/Sandbox execution occurred.
- OFFLINE_PASS: four self-contained tool publishes and real synthetic G3M parser/
  xdelta roundtrip. Foreign package execution NOT_RUN; Linux package builds the
  same authentic candidate independently from its packaged sources.
- BLOCKED: previously recorded official original/40d67856 Wine Steam bootstrap;
  not repeated. This is not a runtime result for the newer candidate. Hosted CI
  remains billing-blocked, no hosted reruns or billing changes.
- NOT_RUN: actual Windows Sandbox/Steam offline readiness, game startup/UI/controls,
  battle/Alarm/Draw/collision/save timing, combat preservation and final playback;
  native macOS/Linux and hardware controller tests.

Commands: AGENTS.md build/seven suites/generator checks,
`pwsh -NoProfile -File tools/runtime/test-sandbox.ps1`,
`python tools/test_runtime_lab.py`, authenticated-input structural validator and
four RID publish commands. Private logs are .research/continuation-*.log; source
fixture verification does not require or upload any runtime output. See the new
operator workflow in runtime-validation.md.

## Direct Windows (no Sandbox) harness — source-only addition

- `tools/runtime/run-without-sandbox.ps1`: added for separate Windows local test
  users, with exact original/patch/Steam identity checks and marked restoration.
- `tools/runtime/test-sandbox.ps1`: AST loop includes the direct runner; static
  regression assertions now cover dedicated account names, two attestations,
  no automated host adapter shutdown, hash/inventory gates, original restore,
  fresh saves/Steam Cloud cache checks, recovery preservation and no automatic
  NATIVE_RUNTIME_PASS. These assertions are **committed but NOT_RUN in this
  response** (GitHub connector changes only; no local PowerShell execution).
- Windows native Steam/game APIs and the new runner: **NOT_RUN**.
- PR review state: **Ready for review**; no merge or release.

## Current-account Windows smoke harness — new, NOT_RUN

- New `tools/runtime/run-current-account.ps1` supports opt-in native Windows
  early-game smoke using the **same existing Windows account**, without
  Windows Sandbox or secondary Windows accounts.
- Preflight; explicit same-account/Cloud-off consent; manual network-disconnect
  check; exact runner/data/candidate/ZIP inventory identity; independent local
  save backup/hash; unique quarantine; marked original-game restoration;
  interrupted-session recovery and completed-session archival are implemented.
- The existing `tools/runtime/test-sandbox.ps1` contains additional static
  checks and its AST loop includes all `*.ps1`, including the new script.
  These tests are **committed but NOT_RUN** in this response. They are
  source assertions, not evidence of actual Windows APIs or game startup.
- Real Windows/Steam launch, original/patch comparison and any gameplay:
  **NOT_RUN**. Steam Cloud/cache and persistent account history cannot be
  certified safe from this smoke workflow. Do not promote InspectedOnly.

## Review and same-account side-copy continuation (2026-10-26)

All following PASS labels are OFFLINE_PASS, not Windows execution:

| Verification | Actual result / boundary |
|---|---|
| Release and seven executable suites | 0 warnings/errors; Core38, Neutral60, Decisions87, History17, Tool55, Saves7; Audit9291 |
| Source/golden freshness | Core verify-native, Neutral verify-gml, Decisions verify-adapters/verify-ui, original audit verify all pass; UI686 emitted comparisons |
| UI/font | 20 Pillow groups;381 Galmuri14 glyphs, deterministic atlas/layout unchanged |
| Current-account protocol | PowerShell7.6.8 on Linux parses ALL scripts, compiles interop declarations and runs67 real temporary-filesystem checks; NOT Windows APIs/Steam/PowerShell5.1 |
| Recovery failure injection | Before/after quarantine and restore rename gaps, previous/truncated journal, absent/empty/Unicode saves, missing protected copy fallback, corruption/identity refusal, identical-content trial quarantine, mid-copy failure, stale original comparison and locks |
| Workflow gate | Actual authentic job expression tested over8 upstream/private/fork contexts; no hosted dispatch |
| Archive | 7 safety groups; ZIP verification preserves exact220-file supplied inventory |
| Authentic compile/serialize/reload |127 pinned original signatures plus parent/empty-event constraints;27 intended hooks;6,245 non-hook originals and original texture/audio/font payloads preserved |
| Candidate refusal | Modified input and original overwrite rejected; pristine data unchanged |
| Packaging | Four self-contained RIDs built on Linux; foreign executable execution NOT_RUN |
| G3M | Real xdelta encode/decode and pinned upstream parser accept synthetic package; authentic export remains forbidden |

Current candidate: 9abd0729f08497f8185ac9540eb514f3a466d41a4a2fcc5f005d484d8fa7ad4d (63,169,638 bytes).
Private evidence: .research/final-*.log, final-authentic/summary.json and review-current/
ledger.json with live review IDs/timestamps/commit/context/result. Original data,
runner, saves, reports, screenshots and patched binaries are excluded from commits.

Snowdrake regression includes Snowdin15 plus one unbanked mixed-encounter kill,
SPARE/FLEE/ACT and wrong-region/stale-baseline cases. Original standard-win returns
now have8 source-derived order cases; scripts that assign total kills are enumerated
independently. Empty monster parent and Mettaton form inheritance are asserted,
without claiming that every scripted zero-EXP exit is closed.

NOT_RUN: native Windows PowerShell5.1/7, file handles/ACLs/capture, Steam Offline
readiness, side-copy official runner launch, original/patched smoke, actual input/
controller/Warning/Forced/HP/inventory behavior. No NATIVE_RUNTIME_PASS or new
COMPATIBILITY_RUNTIME_PASS. Prior Wine failure was not repeated. Same-account
smoke deliberately forbids SAVE/RESET/ending/permanent-history tests, even after
local restoration; opaque SDK/server account state is UNPROVEN.

BLOCKED: hosted CI budget (no reruns); qlty success status with95-blocking-issue
text and login-gated details remains unreconciled, not a code PASS. Windows/macOS/
Linux gameplay evidence and full type6/goal8 path proof remain unavailable.

## Stale-recovery follow-up (2026-10-26)

- Reproduced FAIL at7b8cb3e: later legitimate saves were accepted as trial during
  recovery of an already Restored session. Private resume-repro.log records the
  failing independent regression; no actual personal saves were used.
- OFFLINE_PASS: completed and uncommitted-quarantine recovery refuses later save
  changes (present/absent originals), preserving their independently hashed content.
  Terminal journal corruption with unchanged/later personal states and corrupt
  completion fences are covered. Missing/string original-presence metadata refuses
  recovery.99 total PowerShell
  helper/filesystem/process-record checks run on PowerShell7/Linux; ALL harness
  ASTs and capture interop declarations compile. Native Windows/PS5.1 NOT_RUN.
- OFFLINE_PASS:9 Python archive/path groups, including linked lab ancestors and
  modeled NTFS reparse attributes; actual NTFS junction APIs remain NOT_RUN.
- OFFLINE_PASS: Release0 warnings/errors;264 C# checks and9,314 original-derived
  audit assertions. Encounter bindings/EXP/DEF/own-event paths for three Mettaton
  forms and seven bomb groups come directly from original scripts, not route tables.
- OFFLINE_PASS: generated Core/Neutral/decision/UI freshness;20 UI groups,381
  deterministic glyphs and686 emitted navigation/localization cases. UI unchanged.
- OFFLINE_PASS: authentic validator, four publishes, Linux packaged-source rebuild
  (identical9abd0729 candidate) and synthetic G3M/xdelta parser checks are recorded in .research/resume-* private logs. No runtime
  classification is inferred from any of these checks.
- NOT_RUN: official original/patched Windows execution, Steam offline readiness,
  NTFS crash behavior, hardware input and gameplay. Same-account save/history/endings
  scenarios remain prohibited; source-bounded type6/goal8 remains UNKNOWN.
- BLOCKED: hosted Actions budget (no dispatch), current qlty success status with95
  blocking issues and detail redirect to login (freshly checked this run). No formal
  approval, VerifiedPatch promotion, merge, release or proprietary artifact upload.

The optional private host-stage mock initially refused an already populated old
lab, as designed. A fresh-lab run then exposed a test-only relative-vs-absolute
mapping comparison; both test inputs now resolve before invoking the launcher.
The final fresh-lab run is recorded in resume-host-staging-final.log; no Sandbox/Steam/game execution occurred. Original inventory remained intact.

# 2026-10-30 offline-gate correction (gameplay remains unverified)

Regression coverage separates physically disconnected links with active virtual
interfaces from active/unknown physical links, IPv4/IPv6 Internet flags, malformed
classification/connectivity values, missing physical inventory and query failure.
The actual connected host must refuse; a fixture acceptance is not an executed
offline game or proof of account isolation. The earlier real refused console
attempt is retained privately; no original/patched game execution follows from it.

Fresh Windows checks passed in PowerShell 7 and Windows PowerShell 5.1:
27 network-policy fixtures, the existing 101 current-account checks and the E2E
offline suite. The Python Windows-E2E suite passed 21 tests (one skipped).
The actual connected host was correctly refused by the new read-only gate.
Initial sandbox TEMP/authorization errors and an E2E invocation without the
project Python/Pillow PATH were environment failures; corrected runs passed.
Private logs are under `.research/gameplay-20261030-network/`. None of these
checks launches UNDERTALE or certifies disconnected-host gameplay.

## 2026-10-30 protected-directory retry failure

A subsequent real operator attempt passed network/native non-game checks and
fresh human consent, then failed before any game launch: reapplying the prepared
root ACL through `Set-Acl` required `SeSecurityPrivilege`. An ordinary-user empty
directory reproduced first-initialization success followed by repeat failure.
The fix persists only a fresh private DACL through the .NET directory API and
verifies owner/group preservation plus the exact protected user/SYSTEM rules.
Unelevated PowerShell 7 and 5.1 native filesystem regressions passed repeated
initialization, wrong-owner refusal and child inheritance. NativeTest now includes
the repeat/wrong-owner regression. A separate full NativeTest attempt stopped on
focus/window ownership; it is retained as BLOCKED, not a gameplay PASS. Original
and patched game execution remain NOT_RUN for this failure investigation.

## 2026-10-30 actual startup incident and coordinator repair

A later original side-copy process really ran. The guardian stopped it on an
unexpected descendant before a verified HWND/capture, and Steam logs subsequently
recorded a registered-original launch. Original startup is FAILED; navigation,
patched UI, combat and Forced remain BLOCKED. Endings were NOT_RUN. No game input
was dispatched. Steam account state is NOT_RESTORED.

The failure exposed skipped owned-Steam shutdown after guardian failure and a
misleading zero exit status. Scoped regression fixtures cover independent stop
stages, preserved recovery refusals, evidence-bound completion and nonzero failed
probe status. A review also found diagnostic JSON contaminating the structured
probe return; diagnostics now go to the operator transcript.
All 61 targeted cleanup/completion checks passed with exit zero in PowerShell 7
and Windows PowerShell 5.1, including noisy diagnostics and native failure codes.

Launch-context fixtures exercised exact AppID bytes, pinned identities, malformed
metadata and path/tamper refusals (33 assertions in PowerShell 5.1 and 7). A separate
authentic filesystem-only test passed with the official runner/data, exact ASCII
391540 metadata and unchanged pristine/registered tree digests. These are not
native launch verification. The first Python E2E suite run failed its bounded
synthetic scenario under load; the isolated unchanged scenario passed on retry.
The failure is retained privately rather than counted as gameplay evidence.
The final complete Python E2E rerun passed 21 tests (one skipped) in 89 seconds,
with the production timeout unchanged. Inventory and encoding checks also passed.

Two ten-file original-save backups independently match the existing journal.
Manual recovery is authorized but deferred by the owner; LOCAL_RECOVERY remains
BLOCKED until the absent destination is restored and independently verified.

## 2026-10-30 explicit connected-network exception

The owner authorized accepting connected-network risk. The opt-in flag requires
a directly typed fresh risk nonce in the controller, remains separately bound
to game-launch consent, and is recorded as CONNECTED_RISK_ACCEPTED. Offline is
still the default; legacy Run and all identity/watchdog/recovery refusals remain.
The private original-copy manual recovery script supports the same flag, without
changing the interrupted journal or asserting account restoration.

PowerShell 7 and Windows PowerShell 5.1 each passed 18 new policy checks, including
declined consent, default offline refusal, tampered controller/nonce/disclosure,
independent launch consent and cross-mode refusal. The existing default-network
suite passed 27 checks; cleanup/completion passed 61; native-gameplay offline
tests passed 11. No Steam/game launch, network reconfiguration or personal save
mutation was performed for these tests. Connected gameplay and save restoration
remain unverified; policy acceptance cannot establish either result.
The Python E2E suite also passed 21 tests (one skipped) with the new policy.

## 2026-10-30 autonomous original-probe checkpoint

Policy v5 records the current owner's exact chat delegation as
OWNER_CHAT_DELEGATION for original no-input startup and original-copy recovery.
It does not claim direct terminal entry or approve gameplay/reference review.
The connected-risk record keeps Steam account state NOT_RESTORED; Cloud-off is
owner-reported. No network adapters or global environment settings were changed.

The original official runner genuinely launched in separate guarded attempts,
with exact process identities retained privately. None produced an accepted native PNG at
this checkpoint. Their ORIGINAL_STARTUP result is FAILED, and no screenshot,
navigation or patched-rendering PASS is inferred from process creation. Input
dispatch remained zero. Private evidence retains exact runner/data identity,
process creation records, failure diagnostics and watchdog/recovery results.

The first outstanding original-save manual recovery was completed and
independently verified against the original ten-file digest. A subsequent
watchdog intervention retained its automatic-recovery refusal; a separate,
session-pinned original-copy recovery again verified both backups and the final
ten-file destination. Unknown existing files were never overwritten, and failed
journals remain unchanged. This verifies local content, not Steam account state.

Actual execution exposed path-normalization and capture/heartbeat issues.
Canonical execution paths now prevent slash/relative-work mismatches. A harmless
concurrent run reproduced the repository atomic heartbeat publisher failing on
Windows sharing violations, with transient reader access failures. Heartbeat
publication now retries only those collisions within a bounded interval;
unreadable intervals do not advance the guardian sequence or stale deadline.
Invalid schema, unsafe links, process identity and recovery refusals remain.

Fresh native watchdog tests passed 20/20, including specific invalid-heartbeat
diagnostics, hardlinked-heartbeat refusal, a short exclusive-read gap and a
sustained gap that still stops the owned target on the stale deadline. The fixed
publisher completed a separate 100-update concurrency reproduction. Connected
policy checks passed 26 assertions in each PowerShell edition; cleanup/completion
checks passed 61. Those checks do not themselves classify game rendering.

The subsequent focused original probe retained an authentic 640x480 native intro
capture with matching PID/start/HWND, foreground before/after, pinned runner and
image hash. Agent window activation used the unique observed staged game path;
game input dispatch count remained zero. The watchdog observed natural owned
process exit, cleanup reported no errors, and Steam/game were absent afterward.
Registered/pristine trees remained unchanged. Local recovery completed and an
independent read verified the ten-file original save digest.

ORIGINAL_STARTUP: VERIFIED for no-input startup only. WINDOWS_NATIVE: VERIFIED.
ORIGINAL_NAVIGATION, PATCHED_STARTUP, PATCHED_UI, COMBAT and FORCED: BLOCKED.
ENDINGS: NOT_RUN. LOCAL_RECOVERY: VERIFIED for local content only.
STEAM_ACCOUNT_STATE: NOT_RESTORED. HARNESS: PARTIAL. The intro reference awaits
human meaning/provenance review (owner deferred); no action transition or native plan was invented
from a single frame. Actual original execution occurred; complete gameplay E2E
and patched execution did not. Evidence remains in ignored private JSON/HTML.

## 2026-10-31 actual original UI — interim results

The owner has now approved the earlier original intro/provenance and delegated
scoped UI execution and review. Authentic original game sessions, including PIDs
16688 and 34044, produced native evidence of the title, instruction screen, name
entry and starting room with English text. The private evidence retains actual
process/window identities and capture records. This is genuine original-game
execution; it does not establish complete navigation or patched gameplay.

Observed failure: posted direction messages did not move the character; the
before/after images were identical. Source inspection found the relevant
keyboard_check_direct input path. A guarded SendInput adapter repair passed 19
targeted checks in both PowerShell 7 and Windows PowerShell 5.1. Actual directional
response and reviewed-plan replay remain pending in the original-resume-run.
The collection bounds are a 60-second no-input startup checkpoint and a
240-second acquisition window.

Harness validation passed the native non-game receipt nativetest-821dd975,
27 acquisition refusal assertions, 9 Steam-identity assertions, 37 policy
assertions and bootstrap checks. Dispatch success and these tests are not
independent proof that the game accepted a key or changed state.

| Category | Interim status | Evidence boundary |
| --- | --- | --- |
| HARNESS | PARTIAL | Actual movement and plan replay pending |
| WINDOWS_NATIVE | VERIFIED | Genuine original native windows and captures |
| ORIGINAL_STARTUP | VERIFIED | Authentic original execution and rendering |
| ORIGINAL_NAVIGATION | BLOCKED | No verified direction response or completed replay |
| PATCHED_STARTUP | BLOCKED | Original baseline prerequisite remains unmet |
| PATCHED_UI | BLOCKED | No patched UI execution verified |
| COMBAT | BLOCKED | Independent live behavioral assertions unavailable |
| FORCED | BLOCKED | Independent live behavioral assertions unavailable |
| ENDINGS | NOT_RUN | No ending scenario executed |
| LOCAL_RECOVERY | PARTIAL | Completed original runs: ten files/digest verified; current run pending |
| STEAM_ACCOUNT_STATE | NOT_RESTORED | Connected-network risk accepted; account history not recoverable locally |

Original-save restoration was independently checked against all ten original
files and their digest for completed runs. It does not restore Steam Cloud,
RemoteStorage, achievements or permanent account history. Cloud-off remains
owner-reported. The original-resume-run is still ongoing at this checkpoint;
its outcome must be recorded separately. Authentic images, input records,
failures, JSON/offline HTML and recovery receipts remain in ignored private
.research/gameplay-20261031-delegated-ui/. Complete gameplay E2E and patched
execution are not claimed.


## 2026-11-02 original movement verified; actual patched loader failed — interim

The original-glyph-fixed session (PID21996, HWND133774) independently retained
actual title/instruction/name-entry/starting-room captures and visible left/right
character displacement with input-free follow-up frames. Enter/confirm transitions
were observed. Scoped owner-delegated pixel review certified this exact acquisition;
the exported private native plan was not replayed. The official runner and original
data hashes matched their pinned identities. Normal stop restored all ten original
save files with independent digest verification.

Old patched candidate `4457dbf4` actually executed in PID16876 and failed loading
with `Unable to find function draw_get_font` in owned error HWND658094. No patched
UI verification follows from that launch. Local recovery and registered-install
integrity checks passed. The corrected atlas-glyph renderer produced candidate
`6b7f0fc69c0ffe7369d7145e6371a4619dfdce63f9b2b2fae9b5c9470c17708f`;
authentic compile/reload/preservation passed, as did rejection of in-memory
sprite-origin and glyph-advance corruptions. The repaired candidate has no runtime
PASS at this checkpoint. A stale launch-context candidate pin was then caught
before any game launch/save quarantine and corrected with a regression check.

The original-context-fixed session (PID4564, HWND721186) stopped on the intact
focus/window-owner guard before complete navigation. Its recovery completed and
verified the original ten-file tree. Current original-current-resume collection
and the subsequent corrected patched retry must be reported separately.

| Category | Interim status | Exact boundary |
| --- | --- | --- |
| HARNESS | PARTIAL | Full gameplay scope incomplete |
| WINDOWS_NATIVE | VERIFIED | Real official-runner windows and native captures |
| ORIGINAL_STARTUP | VERIFIED | Actual original startup rendered |
| ORIGINAL_NAVIGATION | VERIFIED | Observed Enter/confirm and starting-room left/right only; exported-plan replay not claimed |
| PATCHED_STARTUP | FAILED | Actual candidate4457 loader failure; corrected6b7 retry not yet verified |
| PATCHED_UI | BLOCKED | Corrected native menu/glyph/input evidence still pending |
| COMBAT | BLOCKED | Independent unsaved live-state assertions unavailable |
| FORCED | BLOCKED | Independent forbidden-side-effect observations unavailable |
| ENDINGS | NOT_RUN | No ending action executed |
| LOCAL_RECOVERY | VERIFIED | Completed sessions: original ten-file content/digest restored |
| STEAM_ACCOUNT_STATE | NOT_RESTORED | Local recovery cannot restore account history |

Cloud-off remains owner-reported; connected-network risk was accepted separately.
No proprietary captures, personal saves or account information are public. Genuine
original gameplay inputs were executed; complete original-plus-patched gameplay
E2E has not been established by this interim checkpoint.


## 2026-11-02 corrected patched startup — subsequent interim result

Original-current-resume (PID27880, HWND983172; start
2026-11-01T16:24:16.8581199Z) completed observed startup/English Enter/name entry
and initial-room left/right movement, corroborated by stable frames. The scoped
review covers all16 native frames and certifies the exact live acquisition only;
exportedPlanReplayed remains false. Normal stop17 restored local content, with
no cleanup errors and unchanged registered/cache/copy observations.

Patched-current-resume genuinely rendered the corrected candidate6b7 intro/title
(PID10000, HWND527944; start2026-11-01T16:30:30.8258369Z). The old unsupported-getter
loader error did not recur. PATCHED_STARTUP is now VERIFIED for candidate6b7;
the previous candidate4457 FAILED result is retained separately. Repeated native
PostMessage Enter/Z failed to advance. Separately recorded Computer Use SendInput
Return at2026-11-01T16:34:09.117Z reached the English instruction screen immediately.
That external diagnostic is not counted as native-chain or exported-plan success.
Normal stop13 and CONTENT_TREE_VERIFIED recovery passed all stable-tree checks.

The corrected adapter uses guarded SendInput for all supported keys, applying the
extended flag only to arrows. Targeted tests passed67 assertions in each PowerShell
edition and14 Python checks. Fresh native non-game receipt24cc confirmed actual
Down/Enter/F10/F12 pairs after handling the WinForms fixture's F10 default-menu
behavior. Actual original-key-fixed and patched-key-fixed gameplay remain pending;
these harness tests do not establish English/Korean patched menu rendering.

Current category changes: PATCHED_STARTUP VERIFIED for exactcandidate6b7;
PATCHED_UI BLOCKED pending actual menu evidence. ORIGINAL_STARTUP and the scoped
ORIGINAL_NAVIGATION remain VERIFIED; HARNESS PARTIAL, COMBAT/FORCED BLOCKED,
ENDINGS NOT_RUN, LOCAL_RECOVERY VERIFIED for completed sessions, and
STEAM_ACCOUNT_STATE NOT_RESTORED. No complete gameplay E2E result is implied.


## 2026-11-03 guarded-key gameplay evidence checkpoint

Original-key-fixed genuinely ran the official original game (PID18280,
HWND396882; start2026-11-01T16:43:37.6996836Z). Its sixteen native captures,
scoped delegated pixel review and immutable certificate verify startup, English
Enter/confirm transitions and initial-room left/right response. Normal stop17
completed CONTENT_TREE_VERIFIED recovery with no cleanup errors and unchanged
registered/cache/copy observations. The raw NEEDS_REVIEW receipt is preserved;
certification is separate and exportedPlanReplayed=false.

Patched-key-fixed genuinely ran corrected candidate6b7 (PID15700, HWND200438;
start2026-11-01T16:49:52.7408260Z). Its twenty actual native captures establish
English input acceptance, English F10 menu, cursor down/up, Korean F12 menu,
menu close/reopen retaining Korean, and return-to-gameplay left movement under
scoped AGENT_DELEGATED pixel review. The authentic archived routekeeper.ini
independently stores quoted locale="ko". The earlier unquoted-format expectation
FAILED and remains retained; a separate raw-format assertion passed and semantic
decoding yields ko. Cross-process settings persistence was NOT_RUN.

The acquisition reached its 240-second bound before right movement was
dispatched. Its raw result remains BLOCKED, not a full patched navigation PASS.
Recovery completed CONTENT_TREE_VERIFIED with no cleanup errors and unchanged
registered/cache/copy observations. The patched-ui-final retry is pending at this
checkpoint. Old candidate4457's actual unsupported draw_get_font loader failure
remains FAILED; corrected6b7 rendered these actual menus after the atlas-sprite
repair. Guarded-key checks passed67 assertions in PowerShell7 and67 in5.1,
14 Python tests, and native non-game Down/Enter/F10/F12 pairs in receipt24cc.

| Category | Current scoped status | Boundary |
| --- | --- | --- |
| HARNESS | PARTIAL | Full gameplay coverage incomplete |
| WINDOWS_NATIVE | VERIFIED | Real official-runner processes, windows, captures and inputs |
| ORIGINAL_STARTUP | VERIFIED | Authentic original rendered |
| ORIGINAL_NAVIGATION | VERIFIED | Enter/English/initial-room left and right only; no exported-plan replay claim |
| PATCHED_STARTUP | VERIFIED | Corrected candidate6b7 actually rendered; old4457 failure retained |
| PATCHED_UI | PARTIAL | Listed menu/locale/cursor/left response observed; bounded run incomplete, restart persistence not run |
| COMBAT | BLOCKED | Independent unsaved live-state assertions unavailable |
| FORCED | BLOCKED | Independent forbidden-side-effect observations unavailable |
| ENDINGS | NOT_RUN | No ending action executed |
| LOCAL_RECOVERY | VERIFIED | Completed sessions restored original ten-file content; stable trees and no cleanup errors |
| STEAM_ACCOUNT_STATE | NOT_RESTORED | Local restoration cannot restore Steam account history |

Connected-network risk remains accepted and Cloud-off owner-reported. No account
isolation, complete gameplay E2E, all-glyph coverage or compatibility promotion is
claimed. Proprietary images, save snapshots and runtime logs remain private.


## 2026-11-03 bounded patched UI retry reached reviewed normal stop

Patched-ui-final actually ran candidate6b7 in the official runner (PID26420,
HWND3605118; start2026-11-02T15:44:37.1332005Z). The controller's live Computer
Use observations and23 native frames cover title/instruction transitions, trial
name entry, the initial room, English F10 menu, cursor down/up, F12 Korean menu,
menu close/reopen retaining Korean, return to gameplay, left and right movement,
and a final stable frame. The first title Enter did not advance; the subsequent
bounded retry reached English instructions. Dispatch alone is not treated as
input acceptance, and the unchanged title frames are retained.

Request24 stopped acquisition with STOPPED_BY_REVIEWED_REQUEST before the
240-second bound. Final local recovery is CONTENT_TREE_VERIFIED in Restored
phase, with no cleanup errors and registered/cache/copyStable all true. The
external watchdog recorded OWNED_PROCESS_EXITED with no descendants. Independent
read-only digest checks matched the original ten-file personal-save tree and
registered installation; no Steam or game process remained. The archived authentic
INI passed the quoted-ko assertion. A separate AGENT_DELEGATED post-pixel review
records SCOPED_UI_OBSERVED; the immutable raw NEEDS_REVIEW receipt is preserved,
not rewritten into a gameplay PASS. This retry supplies actual core patched UI
and both-direction response evidence, while PATCHED_UI
remains PARTIAL for the full requested scope: restart persistence, all glyphs and
all layouts were not tested. Combat and Forced remain BLOCKED, endings NOT_RUN,
and Steam account state NOT_RESTORED. Earlier timeout and loader-failure evidence
remain preserved. No complete gameplay E2E or profile promotion is claimed.

CI follow-up: the first pushed runtime-fix commit exposed a stale localization
assertion requiring the removed draw_set_font call. The updated test checks
locale-atlas selection, current-locale restoration before the footer, and absence
of global font mutation. All37 localization tests passed (one optional skip).
Only test/documentation inventory changed; runtime source and genuine evidence
pins remain unchanged. Hosted rerun status is reported separately.

## Public beta distribution verification (2026-12-02 KST)

Owner-reported manual testing: successful, scope unspecified; independent
native/gameplay verification remains NOT_RUN. Main CI run 41929313599 at
083c6092809d4ce609ecf7f9cfdcc49007d2829e reported success for all four synthetic
matrix jobs and the Windows package step; authentic structural job skipped.
Its artifacts were no longer listed at inspection. New release workflow execution
and public asset verification remain NOT_RUN at time of this change; publishing
requires the new run's successful matrix and fresh ZIP verification.

Initial release workflow run 46908648292 failed before jobs started; the release
predicate contained an unquoted YAML colon. Folded scalar syntax corrects that
parse defect; no new successful execution is claimed yet.

## Repository presentation checks (2026-12-03 KST)

Documentation-only changes: relative file targets and audit hashes checked
against the candidate tree; SVG is original artwork, not runtime evidence.
GitHub rendered appearance and new CI execution remain NOT_RUN at editing time.
No change to gameplay, compatibility or private-input verification status.

Localization parity regression: synthetic in-memory cases exercise duplicate JSON,
missing keys in both directions, mismatched and unsupplied placeholders, and
untranslated copies. The enabled English/Korean catalogs are checked in the same
CI suite. Authentic compilation and gameplay for the revised text are NOT_RUN.

## Locale fallback branch merge verification (2026-12-30)

PASS: Core tests 40/40, including runtime locale fallback; localization tests 37
with one optional E2E skip; localization generated freshness and audit inventory.
PASS: Release builds of Core, Neutral and Decisions test projects. BLOCKED: full
solution Release build cannot restore Microsoft.WindowsDesktop.App.Ref from the
local offline cache. Authentic gameplay remains NOT_RUN.

## Synthetic installer recovery contracts

PASS: Tool tests (76 synthetic checks) cover pending, installed and restored
journals, resumed installs, repeated restores, malformed journals and external
changes while preserving the pristine backup. PASS: audit inventory after
reviewed hash refresh. Actual crash injection and authentic gameplay: NOT_RUN.

## Runtime locale context validation

PASS: Core offline Release tests (43/43), including invalid context schema,
duplicate properties, malformed braces and optional placeholder behavior. PASS:
compiled English/Korean locale verification and language-independent route policy.
PASS: reconciled audit inventory after reviewing the changed files. Authentic
gameplay remains NOT_RUN.

## Save newline validation

PASS: 24 synthetic save preservation checks, including mixed newline rejection,
pure LF and CRLF, UTF-8 BOM, trailing newlines and lone CR rejection. The mixed
newline regression failed against the original parser before the fix. Authentic
save inspection and gameplay remain NOT_RUN; no game files were accessed.
