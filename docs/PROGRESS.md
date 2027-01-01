# Progress and resumption

## Watchdog contract fixtures follow bounded hashing — 2027-01-01 UTC

`tools/test_watchdog_contract.py` mocked `Process.identity()` without the new
`hash_limit` argument, so the portable mocked guardian contracts failed on every
platform on this branch. The fixture now accepts and records the limit, and new
contracts assert configured, default and invalid `executableHashLimitBytes`
handling. Guardian behavior itself is unchanged.

## Runtime locale fallback — 2026-12-12 UTC

PASS: synthetic Core tests exercise deterministic English fallback, unknown locale
selection, partial translations, placeholder mismatches and malformed catalogs.
PASS: compiled locale migration and language-independent policy checks. Translation
completeness remains a separate build-time gate. Authentic game execution and
rendering are NOT_RUN; these synthetic checks do not establish gameplay behavior.

## Intermediate Genocide transition snapshots — 2026-12-10 UTC

The source-modeled Genocide witness now exposes all four settled regional kill
counters, required encounter flags, the stage-completion flag and Snowdrake
availability. The model can expose an ordinary kill before overworld settlement
for a mixed encounter. Late NEO abandonment is decided using the settled
Hotland/CORE count and persists after the pending NEO kill is banked. Sans
advances the final objective without increasing the modeled kill total.

Core compares both Genocide variants against a supported slice of the native
state adapter and the emitted route and objective rules. The model leaves
ordinary EXP, LV, exact room and plot unobserved. Decisions and the original
conditional-slice audit continue to provide separate policy and source evidence.
See [test-results.md](test-results.md) for evidence and limitations. Native gameplay
is NOT_RUN. The compatibility profile remains InspectedOnly and legacy Run remains NO-GO.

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

See [windows-native-2026-10-29.md](windows-native-2026-10-29.md) for the current
environment, deterministic Windows golden repair, owned cleanup, independent
watchdog, private capture bootstrap and source-backed saved-state observer.
The local SDK10.0.403 resolves without changing global.json. Actual DPI192 native
non-game capture/input/recovery ran; synthetic receipts do not certify GameMaker.
No original/patched game or Steam was launched. The final eligible suite and its
per-command exits stay in ignored `.research/windows-20261029/verified-suite/`.
All older counts and Windows NOT_RUN descriptions below remain historical.
The final eligible suite completed63/63 commands; Python221 passed with2 platform
skips; C#274 standard checks plus9317 source/model assertions. Both PowerShell
editions passed fresh GUI receipts. Read-only game Preflight remained BLOCKED on
running Steam; original/patched/UI/combat/Forced/ending execution remains NOT_RUN.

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


## Offline audit continuation — 2026-10-27 UTC

Started from latest remote06acf3d; see [offline-audit-2026-10-27.md](offline-audit-2026-10-27.md)
for phase disposition, A21–A30 findings, commands, repro evidence and remaining limits.
Fixed strict/portable locale metadata and missing-key validation, preview drift,
mutable public rule/locale arrays, bounded model/parser inputs, case-variant history,
builder/G3M ancestor aliases and incomplete runtime archive inventory verification.
The full contributor workflow now includes preview/coverage. Existing EN/KR237 keys,
393 glyphs, native hooks and candidate4457dbf4 remain unchanged. InspectedOnly and
same-account NO-GO remain. No game/Steam launch or hosted CI rerun.


## Multilingual localization continuation (2026-10-27)

See [localization-validation.md](localization-validation.md) for the current scope,
commands, actual results and limits. The locale registry/catalogs now drive C# and
native GML, language paging/settings tags, glyph subsets and licensed font injection.
English/Korean237 keys;393 glyphs; contributor add/build tested without rule edits.
Candidate4457dbf4 replaces9abd0729 only as offline evidence; InspectedOnly and
Steam same-account NO-GO remain. No game/Steam launch, merge or release.


Updated 2026-10-27 (KST). Continue PR #1, branch feat/routekeeper-foundation. PRIVATE;
no merge, public release, profile promotion or original save/history mutation.

## Current non-runtime continuation (2026-10-27 KST)

Starting/fetched remote HEADbf552d788cbf89c4ee79af6a9e5fbd030f85413e.
PR1 remains OPEN/READY. See non-runtime-status.md for the current matrix, exact
commands, source/tool provenance and remaining limits; previous totals below are
historical. All173 tracked paths are covered by the refreshed audit inventory.

Implemented/fixed: unconditional pre-effect NO-GO Run gate; exact CLI scratch-path
collision/dangling-output refusals; private structural work boundary and per-run
exclusive logs/summary; bounded/cancellable process output and strict version
response; G3M whole-string/portable aliases; commit-pinned Actions; resource metadata corruption guards; LF text
checkout; explicit-reviewed-path audit refresh/verification. Synthetic input
overwrite and authentic scratch-collision failures were reproduced before fixes.

Current local PASS: build0 warnings/errors,271 standard checks plus9314 bounded/
source-golden assertions;101 PowerShell synthetic checks; private-validator5,
inventory3, workflow2, archive9, UI20 groups;381 glyphs/686 emitted UI comparisons.
Authentic compile/serialize/reload/preservation, all27 hook links/all115 golden
source hashes/127 binding signatures,4-RID single-file publish and actual xdelta/
upstream G3M synthetic roundtrip pass. Candidate9abd0729 remains identical and
InspectedOnly. Source/technical references now distinguish SOURCE/CORROBORATED/
MODEL/HYPOTHESIS/RUNTIME. No unsupported interception or guessed reachability added.

Same-account game launch stays NO-GO and is now actually disabled in code.
Valve FileDelete/Cloud documentation does not prove same-account isolation.
Preflight and guarded existing-session recovery remain available. Native game,
Steam, Win32 APIs, PS5.1 and foreign OS execution are NOT_RUN. No hosted CI rerun.
Qlty95 detail remains login-BLOCKED. Neutral6/goal8 remains UNKNOWN; exact missing
zero-EXP cross-instance death/reward/return graph closure is documented.

## Pre-runtime whole-repository audit (2026-10-26)

Baseline818fabab; PR1 stays OPEN/READY. See code-audit.md and audit-coverage.json
for the complete per-file inspection inventory, findings, exact commands and limits.
No official game, personal saves or registered Steam installation were used.

Confirmed defects reproduced before fixing: installer followed linked ancestors;
private font export could overwrite a linked disposable original; build receipts
inherited VerifiedPatch for a different candidate. Ancestor rejection/CreateNew
outputs/exact-output receipt approval now have executable regressions. New read-only
audit closes all27 hook dispatch links and all115 original-golden source hashes.

Current PASS: Release build0 warnings/errors;268 standard C# checks plus9,314
original-derived/ordered-model assertions;33 generated GML files byte-identical;
381 glyphs,20 UI groups,686 emitted UI comparisons;99 PowerShell filesystem/failure
checks plus AST/interop compilation;9 archive groups;8 workflow contexts. Authentic
compile/serialize/reload/preservation/refusals,4-RID publish and upstream-parser
synthetic G3M roundtrip pass. Candidate9abd0729/InspectedOnly is unchanged.

Same-account game smoke is NO-GO: original startup can mutate Steam permanent
history; SDK/account isolation and Windows API/NTFS behavior remain unproven.
Qlty's success/95-blocking status redirects to login: issue details BLOCKED, not
passed. Both prior inline findings remain fixed but their outdated threads are
unresolved; automatic COMMENTED reviews are not formal approval. No hosted CI was
rerun. Historical test totals below describe earlier commits, not current totals.

## Current follow-up: stale-recovery refusal (2026-10-26)

Continue existing PR1 OPEN/READY; preceding milestone below remains historical.
Fresh authenticated review/comment/thread/check pagination on7b8cb3e found no new
technical finding: prior inline4371176621/4371176628 remain fixed in current source,
while their GraphQL threads are unresolved/outdated. Automated summary is not
formal approval. Private per-run review ledger records IDs, edits, HEAD and tests.

A new executable regression FAILED on7b8cb3e: recovery of a Restored session could
archive later legitimate personal saves as trial and restore an older snapshot.
Changed originals before the pending quarantine rename had the same risk. Fixed
both: completed/uncommitted sessions now refuse changed presence/content without
mutation. A separate flushed restoration-completion fence prevents an older active
journal revision from rewinding later personal progress after current-journal
corruption. Ill-typed/missing original-presence metadata also fails closed. Independent
snapshot fallback remains available only after committed Running/Restoring states.

Process guards now validate Steam/game start time and path as well as PID, refuse
concurrent/redirected runners, and check after game exit; no foreign process is
killed. Windows relative-name guards reject device/trailing-dot aliases. Python lab
checks all ancestors and reparse attributes, including linked metadata paths; no
automatic path resolution hides a junction. Native APIs remain NOT_RUN.

Original encounter->actor->setup fixtures now bind three armored Mettaton forms
(groups48/57/80; enemies33/40/50;HP9999/DEF999/EXP0) and seven bomb encounters.
The bomb's9 own events only initialize killed0; its actual parent is the empty
monster parent. This narrows own-event and unbuffed LV1 attack paths, not all
cross-instance script dispatch. Type6/goal8 remains UNKNOWN/advisory; no universal
Forced promise or speculative automatic interception was added.

Local results for this follow-up are in test-results.md:264 C# checks,9,314 audit
assertions,99 PowerShell filesystem/process-record checks,9 archive/path groups,
20 UI groups,381 glyphs and686 emitted UI comparisons. Authentic rebuild/reload,
original preservation and4-RID packaging are rerun; native game/PS5.1/Steam smoke
remain NOT_RUN. Candidate9abd0729 and InspectedOnly remain unchanged. Do not retry
budget-blocked CI. Qlty success/95-blocking-issue detail still redirects to login.
Operator commands and fail-closed recovery limits are in runtime-validation.md.

## Current review/same-account milestone (2026-10-26)

Resume on feat/routekeeper-foundation, PR1 OPEN/READY. Existing a76b08b source was
fast-forwarded before work; do not restore Draft or revive the install-swap harness.
This section supersedes historical current-account and Sandbox descriptions below.

- Fresh authenticated paginated reviews/inline/issue comments, nested thread
  resolution/outdated state and HEAD checks were fetched, not inferred from old
  summaries. Both actionable inline findings at a76b08b were confirmed: pending
  mixed-battle Snowdin kills bypassed the last Snowdrake guard; private forks could
  dispatch the authentic workflow. Shared pending regional projection and ACT/
  SPARE/FLEE guards now cover the former; job-level upstream/private/non-fork gate
  and eight-context test cover the latter. Threads may remain unresolved/outdated
  on GitHub; local fixes are not reviewer approval. Private ledger is .research/.
- Same-account harness completely replaces registered-install swaps with an
  atomically staged, exact-pinned side copy. Registered Steam libraries are read
  only; no admin, extra OS user, Sandbox or VM is required. Legitimate Steam must
  work offline; early runner exit/redirect fails closed, with no SDK bypass/fallback.
- Atomic verified local snapshots/quarantine/journal recovery, exclusive locks,
  link/case/stream/permission checks, client registration/signature, read-only Cloud
  cache fingerprints and private observation/capture are implemented. Actual NTFS/
  Windows APIs/Steam behavior remain NOT_RUN. Existing app cache FILES or permanent
  history block smoke: do not delete personal data to bypass these gates. Local
  content restoration never proves account/Cloud/server rollback or isolation.
- Patched smoke requires an archived restored original with explicit operator
  startup/English/keyboard/battle observations and identical tool/client/install/
  local-save/cache baselines. No process/zero-exit/screenshot auto-grants PASS.
  Legacy schema1 install swaps fail closed pending separate manual recovery review.
- Original battlecontroller win/room return goldens now cover reward collection
  before exit; kill-write sites and empty Mettaton parent/event evidence are pinned.
  Type6/goal8 remains UNKNOWN; partial closure does not prove global reachability.

Current OFFLINE_PASS: Release build,264 C# checks (38/60/87/17/55/7),9,291 independent
original-derived/ordered-model assertions,20 UI groups,381 deterministic glyphs,
686 emitted UI cases,7 archive groups,8 workflow contexts and67 PowerShell helper
filesystem/failure checks. All generated source checks and authentic compile/reload/
unchanged-resource checks pass;127 source signatures and27 original hooks validated.
Candidate SHA256: 9abd0729f08497f8185ac9540eb514f3a466d41a4a2fcc5f005d484d8fa7ad4d.
Four self-contained packages publish locally; Linux standalone authentic build produces the identical candidate and
synthetic G3M parser/xdelta roundtrip passes (see test-results.md).
No new native or compatibility runtime PASS. Profile remains InspectedOnly.

Hosted Actions are budget-blocked; never rerun to chase this. Legacy qlty status
says success but description says95 blocking issues; its detail URL requires login.
Those unspecified issues are NOT independently cleared; source review approval,
Windows native safety/Steam/UI/battles and native macOS/Linux still block merge,
compatibility approval and release. See runtime-validation.md for exact operator
commands, stop/recovery conditions and private evidence. Keep source-only commits.

## Newly implemented beyond the foundation

- Source-backed Pacifist/Soulless, ordered Genocide/Soulless and Neutral rule model;
  resolved-event deadlines, Snowdrake exhaustion, Sans/barrier/farewell progress,
  epilogue variants and pure RESET/TRUE RESET history previews.
- 18 specific Neutral targets plus Any, the original call selection/subbranches,
  eight optional selectable call-condition goals and earlier-ending/history constraints.
- Native live state adapter; 88 pinned source signatures and 34 manifest expressions,
  plus qualified context/availability/aliases. Only genuinely missing observations
  remain unknown. No guessed native flag binding is used.
- Complete settings selection for the implemented targets, all four modes,
  spoiler level, EN/KR, progress/objectives, persistence and both pad backends.
- Source-validated pre-effect FIGHT/SPARE/FLEE, water departure, four boss-entry and
  final epilogue and pre-consumption Muffet item-escape guards. Scoped Forced refusals; non-forced acknowledgement/retry.
  Reserved Neutral kill budgets, friendship-before-kills protection, repeatable vs
  one-time encounter and last-live-Snowdrake distinction, no EXP/flag/history repair.
- Independent source builder using a disposable original, verified-profile-only
  build/install command, executable-header architecture inspection, packaged native
  sources/assets/notices, resource-level version diff and private structural CI.

## Current evidence

Release build has zero warnings/errors. Local executable suites: Core38,
Neutral60, Decisions82, History17, Tool55, Saves7 (259 C# checks + 8,564 audit assertions plus 18 offline UI groups and 4 archive groups). Source interpreters
compare route/status/objective/progress/condition/policy cases, including 6,000
additional call-goal snapshots and 20,000 warning transactions. These are not a
GameMaker VM. Authentic compile/serialize/reload passes; all 6,246 non-hook original
code resources, original textures/audio/fonts and resource counts are preserved.
The standalone .NET builder generated the same candidate as direct compilation
at its tested snapshot. See test-results.md for commands and precise limitations.

Commit 113d922 passed all four synthetic/package and all four private authentic
structural jobs in Actions run 40114230381. Later boundary/item-guard changes have
local verification. Hosted CI is blocked by billing; do not retry it.
Private structural jobs fetch only data.win, upload no private artifacts and clean
working copies. The source/tool package contains no game data or personal saves.

## Not complete / not verified

- Windows runner/media/manifest now supplied and hash-verified. Official original
  and patched runner bootstrap was attempted via QEMU-user/Wine10/Xvfb; both stop
  at SteamAPI_InitSafe failure, mainwindow failure and an illegal instruction.
  No authorized Steam client session is available in the isolated container. No
  bypass was used. Native Windows and all actual gameplay remain NOT_RUN.
- Forced does not cover every scripted death/decision. A late quota discovered
  inside an active battle is advisory to avoid trapping play. Further friendship
  decisions and alternative interaction paths need adapters/scenario tests.
- Call conditions are selectable; exclusive dialogue-slot selection is not
  implemented. GUI fullscreen/resize behavior and controller hardware remain untested.
- Windows x86 identity and supplied Steam build/depot metadata are recorded.
  No macOS/Linux game data/runner profile is fabricated. Installer refuses it.
- G3M2.0.0 package generation is implemented and tested against its current parser
  and synthetic deltas. Authentic export requires VerifiedPatch and a verified data
  location; neither exists yet. Audited release remains pending.

## Latest continuation

Implemented native-style submenu navigation, one-line HUD, 3px borders, yellow
selection, heart cursor and bounded original-style warnings. Native English font
is retained. Korean now uses licensed Galmuri14 bitmap source with deterministic
one-bit atlas, common baseline, 18px cells and explicit overhangs. Full generation
is offline/stdlib; preview tests use pinned Pillow. One unused controller button
suffices to open/acknowledge; original directions/confirm/cancel navigate. Closing
settings consumes its confirm/cancel press to avoid a second vanilla action.

Added recoverable pre-hangout interception for unbefriended Neutral variants and
pre-effect final Shyren Hum protection. Ordinary ACT/earlier Hums remain available.
Already BLOCKED targets fail open rather than trapping mandatory battles. These
are source-validated policies; gameplay remains NOT_RUN.

G3M export uses actual mod_config2.0.0, pristine target_hash and delta source_hash,
verified profile/location/candidate, disposable xdelta encode/decode and a new
reproducible ZIP. Its current parser accepted the generated config; full synthetic
roundtrip passes. Nothing was installed or released. See installer.md/ui-fonts.md.

## Latest call-goal / regression continuation

Added all eight positive call-condition goals, compatibility/dependency checks,
EN/KR objectives and persisted selection. Neutral settings split ending type from
call condition; Any means any Neutral type, and epilogue0 means No preference.
The approved 320x240 pixel layout, native English and Galmuri14 style are preserved.
Font output regenerates coverage only. New private deterministic previews include
both Neutral submenus and pre-SAVE warning; previews never execute game events.

Added pre-SAVE/use/discard guards, starting-armor and healing-item classification,
shared EXP threshold, last-Dogi Stick and last-live Snowdrake ACT protection, and
pre-descent hidden-lab protection for Neutral targets. Existing friendship/water/
boss/kill-budget hooks now consume optional goal requirements too. Conditions are
not exclusive dialogue selectors: original call slots can overwrite each other.

Fixed optional observation reads placed inside the unready branch, complete
unknown initialization, unsafe settings availability before game-state readiness,
mode/context acknowledgement reuse, spare-command alternating warnings, menu-close
Step-order leakage and held-direction replay across warnings. WarningSession is
shared executable C#/generated GML, not a second UI-only implementation.

## Independent original-condition audit

See ending-audit.md for the source/evidence matrix. Original conditional slices
produce independent golden expected results; shared C#/GML parity remains a
separate test. Corrected Exile robot greetings (Undyne must survive), Neutral
DecisionMonitor's empty-requirement bypass, reserved boss-kill capacity, the optional
friend-call water deadline and a greeting condition absent from original source.
Added explicit original opening-slot overwrite projection. The total20 Leaderless
boundary is correct: four major boss kills count, so it means16 other kills in
that branch. Regional counters settle from kill deltas after battle return.

Mettaton EX thresholds are unchanged:12000 before turn19,10000 from turn19.
Interception is before con90/dialogue and talked/attack scheduling. Passive/Active
wait for one acknowledgement; scoped Forced suppresses that local qualification
and takes the original attack branch. Ratings, HP, EXP and history are not rewritten.
This is compiled/source-tested, not a runtime timing guarantee.

Snowman guidance now distinguishes carried/stored/obtainable/exhausted, both boxes,
full inventory, normal replacement allowance and the three-piece Genocide path.
The pixel UI/Galmuri14 style is unchanged; only string coverage was regenerated.

## Next independently actionable work

1. Extend golden audits beyond the extracted conditional slices into more original
   event interactions, including encounter suppression and optional calendar/event
   battles after friendship, and compound LV1/Exile EXP/kill feasibility. Scalar
   condition matching is not a complete encounter-path reachability proof.
2. Expand the offline scheduler beyond warning/modal/rating boundary models to
   actual alarm, Draw, collision and save/reload event interactions. It is not a VM.
3. Audit remaining scripted automatic resolutions before adding Forced guarantees.
   Permanent Erase/Do Not choices remain with the player.
4. Hosted CI is BLOCKED by account billing; no retries or billing changes. The new
   independent suite is included for future authorized runner availability.

## Newly implemented runtime/reachability continuation

Numeric Draft Release API download verified ZIP9c8fa123…f265d and all220 files.
Paired data matches the audited hash; external assets/runner/manifest are present.
Stream-flag audio metadata has four absent filenames with nonempty embedded
references; their actual resolution/playback is NOT_RUN, not an assumed missing
required file. All212 external files are inventoried privately. See runtime-validation.md.

Runtime tooling commit: fe675b4 (exact-runner gates and isolated validation harnesses).
Added pinned archive staging, path/case/symlink safeguards, immutable input hash
verification, separate disposable run copies/profiles, a reproducible Wine/QEMU
smoke and Windows Sandbox/Steam harness. Native harness is NOT_RUN and refuses
normal accounts, existing saves/Cloud caches, unsafe mappings and changed binaries.
Installation now checks the exact runner; native profiles cannot omit that pin.

RunTransitionModel and GenocideTransitionModel execute ordered encounter/boss,
friendship/water, inventory, prior-Neutral and delayed counter transitions. The
CLI analyze-reachability evaluates171 settings combinations:74 have bounded source
witnesses,95 have source-backed contradictions,2 remain UNKNOWN. All18 concrete
Neutral types have witnesses within this abstraction; neither RNG/movement nor
combat victory nor actual endings are proven by it. Pacifist/Soulless and ordered
Genocide/Soulless prerequisites are also modeled; permanent history is an input.

Fixed the model's Loox reward using original battlegroup/setup linkage (7), not
shared rule assumptions. NEO at39 kills sets abandonment before returning; the
later counter40 yields stage15, not a repaired Genocide. Original XP thresholds,
post-boss encounter suppression and turn25->20 EX attack wrap are golden-derived.
100-cycle EX source-event tests cover repeated qualifications and both Step orders.
Unproven LV1 plus types4/6 remains UNKNOWN: only that level restriction becomes
advisory in Forced; independently verified boss protections remain enforceable.

## Runtime-only queue / next source work

Use a legitimately owned, authenticated Steam client inside a fresh isolated
Windows environment; no credentials or additional files are requested in chat.
The harness and commands are in runtime-validation.md. Confirm startup, actual
EN/KR UI, hardware controls, battle/Alarm/Draw/collision timing, saves/RESET and
actual endings before promotion. Mac/Linux still require their own exact inputs
and native execution. Keep InspectedOnly; no release, merge or hosted CI retries.

Extend the bounded witness graph over optional/scripted zero-EXP outcomes and
remaining encounter/backtracking cases before resolving the two compound UNKNOWNs.
The current transition model is not a full GameMaker scheduler or path explorer.
Removed a vacuous modeled HP/EXP/inventory assertion: source-event scheduling cannot
prove those preservation properties; actual battle verification remains NOT_RUN.
Both Windows scripts pass PowerShell7.6.8 AST parsing; the initial normal-account
refusal was exercised on Linux. All Windows API calls remain NOT_RUN.
Task-owned tool images, failed prefixes and duplicate candidate copies were cleaned;
the verified inputs, prepared lab and useful private evidence were retained.

Private data stays in private-data/; decompilation, native English atlas, candidates
and experiments in .research/. Follow private-data.md for cleanup; provider backup
deletion is not promised. No high-risk merge or public release was performed.

Baseline implementation commit: 9a82745 (independent original-source ending audit,
Neutral API/budget/greeting corrections, EX automatic outcome protection and
Snowman acquisition/storage guidance). Previous call-goal implementation:5a8b0f2.
Earlier implementation commits: da5af7b (native pixel UI/font/guards),58a1ebe (G3M),
5e6f8c6 (CI),cf030fa (gameplay-focused copy and baked-font previews). Previous structural
output was 40d6785666582fff49ba3e481076a174f1722bb6bad365b8bdf13ccfafbf787b.
All four standalone tool packages publish; the Linux package builds that exact
output and completes the real synthetic G3M roundtrip. Hosted billing is still
blocked. Official bootstrap evidence exists, but gameplay remains BLOCKED.


## Latest: optional encounters, event ordering and native operator harness

Existing branch/Draft PR1 continued; no Wine retry, hosted CI run, merge or release.
The previous40d67856 patched runner's bootstrap remains BLOCKED; the NEW6a49b85c
candidate has only offline evidence. Both native and compatibility execution of
this new candidate are NOT_RUN. Keep InspectedOnly.

Added an Art Club/So Sorry event witness after clean friendship, including the
calendar gate and original11-hit Step/Alarm death path. Type4/goal8 now has a bounded
source-model witness; type6/goal8 stays UNKNOWN. Matrix:75 witnesses/95 source
contradictions/1 unknown out of171 settings. Jerry backtracking/FLEE and its1EXP
reward are modeled; nine Jerry plus So Sorry reaches LV2. See ending-audit.md for
zero-EXP exclusions and the remaining scripted-return/inheritance proof obligation.

Fixed unbanked EXP omission, same-room reload acknowledgements, stale decision
snapshots, and bounded-model wrong-region boss/settlement/water transitions.
Only the still-unproved type6 LV constraint is advisory; known protections remain.
Added original-derived Art Club, So Sorry Step/Alarm and repeated-settlement goldens;
UI style/font family and layout are unchanged. Golden/parity/model scope is distinct
from actual scheduler/input/save safety.

Sandbox now stages only pinned allowlisted files in a read-only mapping, excludes
the host lab/account manifest, checks the full inventory identity, preserves the
registered VM installation, requires a fresh VM per case/history scenario (save stashes cannot isolate Steam
cached history), preserves same-case settings, requires offline Steam
attestation and disables adapters before launching. Checkpoints remain VM-only; restore refuses active Steam/nonempty app caches;
foreground game-client captures avoid desktop/Steam windows. Source/guard/interop
and private host staging pass on Linux with Sandbox dispatch mocked. Windows APIs,
offline entitlement and actual Sandbox remain NOT_RUN; no credential is requested.

Next independent work: close type6's zero-EXP actor and scripted-return/reward graph,
and expand source-derived scheduler projections beyond the audited subsets.
Operator next action: follow runtime-validation.md steps1..4 inside a fresh Windows
Sandbox, run original then patched cases, record the scenario matrix. Never disable
isolation checks if a mapping/cache is refused. Do not reconnect the disposable VM
before discarding it. Hardware pad and macOS/Linux native tests remain pending.


Latest local evidence: build0 warnings/errors;261 base checks +9,282 audit/model
assertions; UI19 groups +686 emitted UI cases; archive7 groups;118 source pins and
native event/parent/room-link structural checks; authentic compile/reload and
packaged-source output6a49b85c. Foreign package/native gameplay remain NOT_RUN.
All private logs use .research/continuation-*; original220-file inventory verified.

Game/audit continuation commit:5e25ee2. The following native-harness commit keeps
all Windows execution NOT_RUN; inspect git log for the exact resume head.

## Optional native Windows test without Sandbox (source-only)

The user requested Windows Sandbox not be required. Added
`tools/runtime/run-without-sandbox.ps1`, a native Windows operator harness
for two dedicated standard local users (RKTestOriginal and RKTestPatched).
This is **not** a direct test on the personal Windows account. Each user must
have its own Steam installation inside LocalAppData, no preexisting game
saves/Cloud cache, Steam Cloud disabled, Steam Offline Mode, and all
network adapters manually disconnected. The script never disables host
networking, never reads personal saves and never requests Steam credentials.

The runner validates the exact 220-file inventory, candidate and executable;
only allowlisted game files are temporarily installed into that dedicated
user's Steam library. Unique install markers, try/finally rollback, explicit
session identity, and preserved staged recovery evidence protect against
partial failures. JSON results cannot auto-claim gameplay PASS.

`docs/runtime-validation.md` documents the full per-user workflow. Added
cross-platform static guard assertions to `tools/runtime/test-sandbox.ps1`
(its AST loop now includes the new runner). **No real Windows API, Steam,
game startup, input, save, or ending validation has occurred**. Native
execution remains NOT_RUN; exact profile stays InspectedOnly.

PR #1 was changed from Draft to Ready for review at user request; it
remains open, unmerged and unreleased. Source-only review is appropriate,
but native tests and compatibility sign-off must still block merge/release.

## Historical superseded same-account install-swap workflow (NOT_RUN)

Responding to the requirement of **no extra Windows user accounts** and no
Windows Sandbox, added `tools/runtime/run-current-account.ps1`. It operates
on the user's existing unelevated Windows profile, subject to explicit
same-account risk acceptance and Steam Cloud-off / Offline Mode attestation.
It checks that all network adapters were manually disconnected but does
not alter host networking. It verifies exact pinned original/runner/patch
hashes and the private ZIP inventory.

Before starting Steam, it snapshots and independently hashes personal
UNDERTALE saves, then temporarily quarantines the originals on the same
profile volume. It uses a uniquely marked disposable install swap
with finally-based rollback. After game exit the operator must exit Steam;
only then are local saves restored and test saves retained separately.
Interruptions retain session markers/backups and support explicit `Recover`;
a successfully restored session can be `Archive`d before another variant.
Personal Steam cache/account-side permanent history are not isolated or
automatically reset, so this is **smoke-only**, not ending/RESET verification.

The earlier no-Sandbox two-user workflow and Windows Sandbox workflow remain
optional alternatives. The PR stays Ready for review, open and unmerged.
These are source modifications with static audit assertions, **not**
Windows-native test results: native startup, save safety and gameplay
remain NOT_RUN; compatibility remains InspectedOnly.

# 2026-10-30 Windows offline-gate correction

The owner requested physical Internet disconnection without disabling VMware,
VirtualBox, Tailscale or hidden miniports. A real refused attempt retained under
ignored `.research/gameplay-20261029-session2/` showed the old any-adapter-Up gate
blocking after Wi-Fi was disconnected. No game was launched by that attempt.

The shared read-only gate now requires a nonempty, Boolean-classified hardware
inventory with explicitly disconnected/disabled/not-present physical links and
Windows NLM reporting no IPv4/IPv6 Internet connectivity. Virtual links may remain
Up. Unknown states/query failures still refuse. It never changes adapters, VPNs,
firewall rules or Steam settings, and sends no external probes. NLM is advisory;
this combined observation is not a Steam account sandbox or a guarantee against
reconnection/deferred synchronization. Existing repeated checks, Steam/Cloud,
fresh consent, save transactions and watchdog remain mandatory. Shared-helper
changes invalidate earlier prepared seals; a fresh preparation is required.

# 2026-10-30 actual original startup interruption

The genuine original side-copy process started but the watchdog stopped it after
an unexpected descendant appeared. Steam subsequently launched the registered
original; no owned HWND or authentic screenshot was retained. Original startup
is FAILED, original navigation and patched tests are BLOCKED. No gameplay PASS
is implied. See windows-startup-incident-2026-10-30.md for evidence boundaries.

Independent shutdown stages, honest failed-probe exit codes and isolated
diagnostic output now address observed coordinator defects. Exact-app launch
metadata is confined to verified disposable copies with fresh policy-v3 consent.
Authentic filesystem preparation passed without changing the registered install;
native retry remains unverified. Owner-approved manual save restoration is still
pending physical disconnection. Both independent ten-file backups match the
original journal. No game retry is permitted until recovery is verified.

# 2026-10-30 connected-network policy option

The owner explicitly accepted connected-network risk. Experimental execution and
recovery now offer -AllowConnectedNetwork with a fresh direct risk nonce, separate
from fresh game-launch consent. Default offline and legacy guards remain intact.
Consent/journal/result/recovery records identify the accepted connection risk;
they never claim account isolation or account restoration. No game retry or save
restoration follows from implementing this option. Existing manual recovery is
still pending; its private script now supports the same reviewed opt-in.

# 2026-10-30 autonomous original-probe checkpoint

The owner's newer connected-network request explicitly delegates the original
no-input startup probe and original-copy recovery. Policy v5 records that exact
statement as OWNER_CHAT_DELEGATION, never as a typed terminal nonce. This narrow
scope does not approve navigation references, gameplay input or patched execution.
Cloud-off is owner-reported; Steam account state remains NOT_RESTORED.

Earlier pending manual recovery is now complete: the original ten-file save tree
was copied only to an absent destination and independently matched its original
digest. A later watchdog intervention also required a separate pinned manual
copy recovery; both original backups and the restored ten-file tree verified.
Failed journals and watchdog evidence remain preserved.

The genuine original runner actually launched in subsequent probes (observed
process identities retained privately). These attempts retained no accepted native PNG, so
their ORIGINAL_STARTUP result is FAILED, not VERIFIED. No gameplay input was
sent, and these launches do not verify navigation, patched UI, combat or Forced.
A canonical-path correction addresses an earlier refusal before game launch;
window-stability observations and capture diagnostics preserve remaining failures.

A harmless concurrent reproduction proved a heartbeat publication/read sharing
race. Heartbeat-only bounded publisher retries and bounded unreadable intervals
now preserve the unchanged watchdog deadline; invalid data/links still refuse.
Twenty native watchdog tests passed, including short sharing gaps and stale
termination under sustained sharing denial. Connected-policy checks passed 26
assertions in PowerShell 7 and 5.1; cleanup/completion checks passed 61. These
checks are independent of game-rendering verification. A further focused native
probe was evaluated separately; see the later result below.

## 2026-10-30 authentic original startup captured

The later focused probe captured the genuine original intro in the owned native
window, with matching process start time, HWND ownership, official runner hash,
640x480 client pixels, DPI and image digest. The agent activated only the uniquely
observed staged game window through the computer-use tool; no game keys were sent.
Controlled game/Steam shutdown, watchdog natural-exit receipt, registered-install
and prepared-copy integrity checks passed. Automatic local recovery completed;
an independent final read verified all ten original save files and their digest.

ORIGINAL_STARTUP is VERIFIED for this bounded no-input scope. Original navigation
is BLOCKED pending scoped human reference review and missing authentic transition
captures. Patched startup/UI, combat and Forced remain BLOCKED; endings NOT_RUN.
The owner deferred intro reference review; no native plan was approved/exported.
No native gameplay/input baseline or full E2E PASS is claimed. Private JSON/HTML,
capture, process identities, failed attempts and recovery receipts are retained
under ignored evidence directories. Steam account state remains NOT_RESTORED.

## 2026-10-31 delegated native UI testing — interim checkpoint

This checkpoint supersedes the earlier deferred intro review: the owner approved
that original intro and its recorded provenance, then explicitly delegated scoped
UI execution and review. Connected-network risk remains recorded separately;
Cloud-off is owner-reported. Steam account state remains NOT_RESTORED.

The authentic original side copy actually ran in subsequent native sessions,
including game PIDs 16688 and 34044. Private captures and process/window metadata
record the real title, instruction screen, name entry and starting room, with
English UI observed. These observations verify their scoped rendering only;
they do not constitute a replayed navigation baseline or full gameplay E2E.

Posted direction messages produced identical before/after pixels and no observed
movement. Source inspection identified keyboard_check_direct as the relevant
input path. The adapter now supports guarded SendInput; 19 targeted assertions
passed in PowerShell 7 and Windows PowerShell 5.1. Its actual movement result is
still pending. The latest native non-game receipt, nativetest-821dd975, passed;
acquisition refusal (27), Steam identity (9), connected/delegated policy (37)
and bootstrap checks also passed. These are harness checks, not gameplay PASS.

Collection remains bounded: the startup checkpoint allows 60 seconds without
input and acquisition allows 240 seconds. The original-resume-run is ongoing at
this interim checkpoint. ORIGINAL_STARTUP and WINDOWS_NATIVE remain VERIFIED;
ORIGINAL_NAVIGATION remains BLOCKED pending observed direction response and a
reviewed-plan replay. PATCHED_STARTUP, PATCHED_UI, COMBAT and FORCED remain
BLOCKED; ENDINGS remain NOT_RUN. HARNESS remains PARTIAL.

Completed original runs restored all ten original save files with independent
digest verification. That local-content result does not certify recovery of the
ongoing run or restoration of Steam Cloud, achievements or account history.
Authentic screenshots, dispatch/failure records, process identities and recovery
receipts remain private under ignored .research/gameplay-20261031-delegated-ui/.
No complete gameplay E2E result or patched execution is claimed here.


## 2026-11-02 actual navigation and patched-load failure — interim

Actual original-game evidence has advanced beyond the earlier pending-direction
checkpoint. The original-glyph-fixed session (PID21996, HWND133774) captured the
real title, English instruction menu, trial name entry and initial flowerbed.
Guarded Enter/confirm inputs produced the observed transitions; left and right
inputs visibly displaced the character within the same room, with input-free
follow-up frames corroborating the positions. The scoped delegated pixel review
and live-acquisition certificate retain the exact process/window, images, input
history and source pins. This certifies observed behaviors, not a replay of the
exported plan, combat state, focus-loss handling during gameplay or complete E2E.
Normal stop and independent local restoration checks verified all ten original
save files. Steam account state remains NOT_RESTORED.

Actual patched execution exposed a loader failure: old candidate `4457dbf4`
ran in PID16876, but its owned error window reported
`Unable to find function draw_get_font`. PATCHED_STARTUP is FAILED for that
candidate; no patched UI PASS is inferred. The original registered installation
remained unchanged and local recovery completed. The renderer was repaired to
use exact atlas-sprite glyph metrics without unsupported font/alignment getters
or setters. Candidate `6b7f0fc6` passed authentic compile/reload/preservation and
negative glyph-advance/sprite-origin checks; these are not runtime success.

A later prelaunch check caught a stale candidate hash in the separate Steam
launch-context guard. Its exact pin and regression fixture now match `6b7f0fc6`;
the failed preparation never launched the game or quarantined personal saves.
The original-context-fixed retry (PID4564, HWND721186) subsequently stopped on a
focus/window-owner guard before completing navigation, and its ten-file local
recovery verified. Failed evidence is retained. A new original-current-resume
session is collecting the current-source baseline before the corrected patched
retry. Neither current retry success nor corrected patched rendering is claimed
at this interim checkpoint. Combat and Forced remain BLOCKED without independent
live state/side-effect observers; endings remain NOT_RUN. HARNESS remains PARTIAL.
All native images, logs, exact hashes and JSON/offline HTML stay in ignored private
evidence directories. No account-state restoration or compatibility promotion is
claimed.


## 2026-11-02 corrected patched startup observed; input repair retry pending

The subsequent original-current-resume session (PID27880, HWND983172; start
2026-11-01T16:24:16.8581199Z) completed actual startup, English Enter/confirm
transitions, trial-name entry and starting-room left/right movement with stable
follow-up frames. All16 native frames received scoped delegated pixel review.
Normal stop17 produced Restored/CONTENT_TREE_VERIFIED, no cleanup errors, and
unchanged registered/cache/copy observations. Its current-source live acquisition
was certified; the exported plan was not replayed.

Corrected candidate `6b7f0fc6` then actually rendered its intro/title in the
official runner (PID10000, HWND527944; start2026-11-01T16:30:30.8258369Z), without
the old `draw_get_font` error. PATCHED_STARTUP is VERIFIED for this exact candidate
and scope; the old candidate4457 failure remains preserved. Posted Enter/Z did
not change the title. An independently recorded Computer Use SendInput Return
immediately reached the English instruction screen. That diagnostic is separate
from the native acquisition chain, not a native-plan PASS. Normal stop13 completed
CONTENT_TREE_VERIFIED recovery with all registered/cache/copy checks unchanged.

The adapter was therefore repaired to use guarded SendInput for every supported
key, retaining the extended flag only for arrows. PowerShell7 and5.1 each passed
67 input assertions, Python passed14, and fresh native non-game receipt24cc
observed Down/Enter/F10/F12 pairs. Its harmless WinForms fixture had first exposed
an F10 default-menu hang; handled key events repaired the fixture without changing
game guards. These tests do not certify patched menu behavior. A fresh
original-key-fixed baseline is being prepared before patched-key-fixed execution;
PATCHED_UI remains BLOCKED pending actual menu/locale/input evidence. Combat,
Forced and ending boundaries remain unchanged; complete gameplay E2E is not claimed.


## 2026-11-03 observed guarded-key original and patched UI results

The original-key-fixed acquisition actually ran the official original game
(PID18280, HWND396882; start2026-11-01T16:43:37.6996836Z). Sixteen authentic
native frames establish Enter/confirm transitions, English instructions, trial
name entry, and initial-room left/right movement with stable follow-up frames.
Scoped AGENT_DELEGATED pixel review and the immutable live-baseline certificate
cover only those observed behaviors. Normal stop17 completed; the runtime receipt
remains NEEDS_REVIEW and is not rewritten into a PASS. The separate certificate
records exportedPlanReplayed=false. Local recovery is CONTENT_TREE_VERIFIED,
with no cleanup errors and unchanged registered-install/cache/copy observations.

The corrected candidate6b7 actually ran in patched-key-fixed (PID15700,
HWND200438; start2026-11-01T16:49:52.7408260Z). Twenty native frames and the
controller's scoped pixel review establish English instruction/input acceptance,
F10 English menu rendering, cursor down/up, F12 Korean rendering, closing and
reopening the menu in Korean, and left movement after returning to gameplay.
The archived authentic routekeeper.ini independently stores locale="ko". An
initial observer assertion incorrectly expected an unquoted serialization and
FAILED; that record is preserved. A separate read-only check against the actual
quoted INI format passed and decoded to ko. This proves a mod setting file and
in-session menu persistence only, not persistence across process restart.

The 240-second acquisition bound expired before the subsequent right-movement
request was dispatched. This run therefore remains BLOCKED; its observed UI
features do not make it a complete scenario PASS. Recovery independently reports
CONTENT_TREE_VERIFIED, no cleanup errors, and all three stable-tree checks true.
The patched-ui-final retry is in progress at this documentation checkpoint;
no result is inferred for it.

The actual old-candidate4457 draw_get_font loader failure remains retained.
Candidate6b7's atlas-sprite renderer avoids unsupported getters and genuinely
rendered the menus above. Guarded SendInput now covers every supported key;
67 input assertions passed in each PowerShell edition, 14 Python checks passed,
and native non-game receipt24cc observed Down/Enter/F10/F12 key pairs. These
fixture checks are distinct from the actual game frames.

Current scope: PATCHED_STARTUP VERIFIED for candidate6b7; PATCHED_UI PARTIAL.
Original startup and the scoped original navigation are VERIFIED. HARNESS remains
PARTIAL, COMBAT/FORCED BLOCKED without independent live-state/side-effect
observers, ENDINGS NOT_RUN, completed-session LOCAL_RECOVERY VERIFIED, and
STEAM_ACCOUNT_STATE NOT_RESTORED. No complete gameplay E2E or profile promotion
is claimed. Native images, private save observations and runtime evidence remain
in ignored private directories.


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

## Public beta distribution (2026-12-02 KST)

Owner reports successful manual testing and requests distribution. Exact test
scope, build identity and independent gameplay evidence were not supplied. Public
beta only: publish the verified Windows ZIP and SHA-256 checksum from the same
successful synthetic CI run using a separate prerelease tag. Keep the private
input draft, exact-profile refusals, legacy Run NO-GO and native safety gates.
No gameplay or compatibility promotion. No automatic publication on ordinary pushes.

## Player-facing repository presentation (2026-12-03 KST)

Reorganized the public README around download, features, setup, compatibility and
FAQ; added a Korean landing page, original SVG branding, contribution guidance
and issue templates. Preserved the former README as DEVELOPMENT.md. No game code,
profile, release workflow or safety policy was changed. Reference layouts:
UndertaleModTool, G3M, UTDR Mod Manager and Undertale Remastered NS.

Localization parity: English and Korean now have an automated strict JSON, key,
placeholder and untranslated-copy regression in the existing Python CI suite.
The Korean detailed encounter guidance retains its supplied character. Generated
native text is rebuilt; gameplay and authentic candidate validation remain NOT_RUN.

## Locale fallback branch merge (2026-12-30)

Merged current main presentation and distribution changes with runtime locale
fallback validation. Reconciled the audit inventory against the combined tree.
Offline cross-platform checks passed; the full solution build is blocked locally
by the unavailable Windows Desktop reference pack. No gameplay was run.

## Synthetic installer recovery contracts

Added isolated journal-state and interrupted-install recovery contracts, including
external modification refusals and repeated restoration. Invalid SHA-256 text and
empty profile identifiers now fail closed. Authentic game files were not used.

## Runtime locale context validation

Context metadata now rejects malformed JSON, duplicate properties, unknown keys and
invalid field types deterministically before applying optional placeholders. English
fallback and route policy remain unchanged. Authentic gameplay remains NOT_RUN.

## Save newline validation

Read-only save parsing now rejects files containing both LF and CRLF separators.
Synthetic regression coverage preserves pure newline, BOM and trailing-newline behavior.

## Bounded watchdog executable hashing

Executable identity hashing streams regular files within a configurable limit (default
256 MiB). Oversized or unreadable images have unknown identity and cannot authorize
arming or termination. This is an offline change; native Windows behavior remains NOT_RUN.
