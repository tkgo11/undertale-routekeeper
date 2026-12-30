# Contributing to ROUTEKEEPER

Thanks for helping improve this unofficial UNDERTALE mod.

## Bugs and feature suggestions

Open a [GitHub issue](https://github.com/tkgo11/undertale-routekeeper/issues).
Give the exact beta version or commit, operating system, game build if known,
language, guidance mode, reproduction steps and expected/actual behavior.
Mark untested scenarios as such. For a recovery refusal, keep your private
workspace and backups; never delete unknown files to get past a guard.

Never attach original or patched game data, private saves, Steam credentials,
full local paths, unreviewed screenshots or private runtime logs. Review and
redact any report before sharing. See [privacy guidance](docs/private-data.md).

## Pull requests

1. Fork the repository and create a focused branch.
2. Read [AGENTS.md](AGENTS.md) and the [developer overview](DEVELOPMENT.md).
3. Make a small change and add the relevant regression checks.
4. Run the applicable build/tests, generated-source checks and audit reconciliation.
5. Explain what was verified and what remains NOT_RUN or BLOCKED.

Do not weaken exact-profile, Steam, save, consent or recovery guards to make a
test pass. Never launch Steam or the game in public CI. Keep proprietary game
resources and personal inputs outside Git. Follow the existing generated-source
ownership rules and the [localization guide](locales/README.md) for translations.

See [test evidence](docs/test-results.md) for verification scopes. A successful
compile or offline test is not gameplay certification.
