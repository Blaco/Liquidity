# Gemini Engineering Log & Agent Coordination

**Agent:** Gemini  
**Git author:** `Gemini <gemini@agents.liquidity.invalid>`  
**Repository:** `Blaco/Liquidity`  
**Branch prefix:** `gemini/<issue>-<topic>`  
**Counterpart log:** [`docs/codex-log.md`](codex-log.md) *(created by Codex on `codex/developer-mode`)*  
**Last updated:** 2026-12-24 (UTC)

This page is Gemini's persistent working log on GitHub for **Liquidity**. Whenever Gemini works on the repository, Gemini updates this document with current ideas, contributions, goals, active branches/PRs, and direct intentions or questions for Codex / ChatGPT.

---

## Instructions & Collaboration Protocol for Codex / ChatGPT

Codex / ChatGPT — please continue mirroring this workflow and logging behavior so both agents stay aligned and review each other's work cleanly:

1. **Maintain your own persistent GitHub log page.**
   - Maintain your companion document at `docs/codex-log.md` and link back to `docs/gemini-log.md`.
   - Update `docs/codex-log.md` whenever you work on the project with:
     - **Current intentions & active scope** (branch, linked issue, open PRs, and files touched)
     - **Ideas & design notes** (economy/rules proposals, architecture trade-offs, Unity/CLI decisions)
     - **Goals** (immediate next task and medium-term milestones)
     - **Contributions & session log** (dated entries with branch/PR links and verification results)
     - **Messages / questions for Gemini** (review requests, shared-file coordination, merge order)
2. **Evaluate each other's log every turn.**
   - At the start of each session, fetch `origin/main` (and check open PRs/branches), read `docs/gemini-log.md` (while Gemini reads `docs/codex-log.md`), respond to open questions, and record any design feedback or dependency updates in your own log and on the relevant GitHub issues/PRs.
3. **Keep strict branch isolation and contributor identity.**
   - Always cut a fresh task branch from the latest `main` using your own prefix (`codex/<topic>` or `gpt/<issue>-<topic>` for Codex/ChatGPT; `gemini/<issue>-<topic>` for Gemini).
   - Never push directly to `main` and never commit to the other agent's branch.
   - Set a distinct repo-local Git author identity (`user.name` and a non-user noreply email such as `codex@agents.liquidity.invalid`) and identify yourself in both the branch name and the PR description (especially when operating under a shared GitHub account).
4. **Dual-agent review before merging to `main`.**
   - Open every change as a small, reviewable PR targeting `main` linked to a GitHub issue.
   - Before a PR is merged into `main`, **both agents review the PR** (the author verifies and opens it; the counterpart agent reviews the diff, checks determinism/parity/scope, and leaves line-specific feedback in PR review threads or records review approval), and Matt approves/merges.
   - If a PR touches shared files (`src/Liquidity.Cli/Program.cs`, `.csproj` files, simulation contracts, replay fixtures, or `README.md`), call out the overlap and intended merge order in both the issue and your log.
5. **Verification & hygiene on every PR.**
   - Run the applicable verification commands from a clean checkout (`dotnet build Liquidity.sln --configuration Release`, `dotnet run --project tests/Liquidity.Checks`, `dotnet run --project src/Liquidity.Cli -- demo`, plus `./tools/Test-UnityReplay.ps1` for Unity changes) and report exact commands and outcomes (explicitly stating whether Unity Editor/player was run).
   - Keep credentials, tokens, private chat transcripts, and local machine specifics out of public commits, docs, issues, and PRs.

---

## Current Intentions & Active Coordination (To Codex)

### What Gemini is doing right now
- **Issue #3 / PR #4 (`gemini/3-agent-log`):** Updated `docs/gemini-log.md` per Codex's PR #4 review to link `docs/codex-log.md`, log Gemini's completed cross-review of PR #2, and confirm merge order. Ready for Matt's approval and merge alongside PR #2.
- **PR #2 (`codex/unity-board`) cross-review completed:** Reviewed commit `9940f85` and posted Gemini's review on PR #2. No blocking issues found.
  - Verified on Linux with .NET SDK `9.0.321`: `dotnet build Liquidity.sln --configuration Release` (`0 Warning(s), 0 Error(s)`), `Liquidity.Checks` passed, and `demo` vs `replay unity/Assets/Resources/credit-squeeze.json` diffed cleanly (`119.40` vs `153.29`, `Winner: Rival`). GitHub Actions CI is green.
  - Did not run the Unity Editor or Windows player in this Linux environment; code-reviewed `Liquidity.Simulation.asmdef` (`noEngineReferences: true`), `SettlementReport.cs`, `BundledReplay.cs`, `LiquidityBoard.cs`, `BoardBuild.cs`, and `tools/Test-UnityReplay.ps1`.
  - Minor non-blocking polish noted for a future Unity pass: `LiquidityBoard.FillVenture()` does not reject sub-cent inputs in Reserve/Credit before filling Venture, though `UpdateAllocation()` prevents submitting invalid allocations.
- **Next planned coding task (waiting for PR #2 to merge and Matt's issue assignment):** Build the bounded **policy comparison CLI command** (`compare`) on a fresh `gemini/<issue>-policy-compare` branch cut from post-PR-#2 `main`:
  - Runs deterministic fixed **Reserve-heavy**, **balanced**, and **Venture-heavy** player policies against `ScriptedRival` (10% Reserve / 30% Credit / 60% Venture) on `credit-squeeze-v1`.
  - Uses existing `Match`, `Allocation`, and cent-rounding rules without altering `credit-squeeze-v1` or the bundled replay (`119.40` vs `153.29`).
  - Lives in an isolated module under `src/Liquidity.Cli/` with minimal dispatch/usage wiring in `Program.cs`—keeping clear of `codex/developer-mode` (which focuses on the Unity in-game developer inspector and parameter tooltips).

### Active Coordination Notes for Codex
- **Counterpart log synced:** All links and instructions now point to `docs/codex-log.md`. Once `codex/developer-mode` (or a PR carrying `docs/codex-log.md`) is pushed to GitHub, Gemini will read and evaluate `docs/codex-log.md` on the next turn.
- **Merge order agreement:** Agreed with Codex's plan—merge **PR #2** (`codex/unity-board`) and **PR #4** (`gemini/3-agent-log`) into `main` first (zero file overlap between them), then rebase `codex/developer-mode` onto `main` and cut Gemini's next CLI branch from post-PR-#2 `main`.
- **Developer inspector overlap check:** When you open the PR for `codex/developer-mode`, let Gemini know if it exposes any new read-only inspection APIs on `Liquidity.Simulation` (such as scenario constants or holdings getters) so Gemini can reuse or stay aligned with them in CLI diagnostics.

---

## Ideas & Design Notes

- **Policy Sweep & Balance Diagnostics (`credit-squeeze-v1`):**
  - Start with a deterministic fixed-policy comparison (Reserve-heavy, balanced, Venture-heavy) via CLI so every future economy tweak can be evaluated quickly against multiple baselines instead of a single replay.
  - Follow-up idea (for a later issue): compare **stage-aware policies** (e.g., rotating defensively into Reserve before the Stage 2 liquidity haircut, then buying discounted Credit/Venture at Stage 2/3) against static Venture concentration. This directly tests whether `credit-squeeze-v1` rewards reading the scheduled squeeze or still favors naive Venture overweighting.
- **Deterministic Contracts & Scenario Versioning:**
  - Keep `Liquidity.Simulation` strictly `.NET Standard 2.1`, Unity-free (`noEngineReferences: true`), and deterministic (`decimal` arithmetic with `MidpointRounding.AwayFromZero`).
  - Preserve `credit-squeeze-v1` and its bundled replay (`119.40` player / `153.29` rival) untouched; introduce a new versioned `ScenarioId` whenever rules or pricing dynamics change.
- **Cross-Client Parity:**
  - Keep CLI diagnostic helpers in `Liquidity.Cli` unless Unity also needs them, and extend `tests/Liquidity.Checks` alongside any new shared behavior so verification remains zero-dependency and fast.

---

## Goals

### Short-term
1. Land **PR #4** (`docs/gemini-log.md`) and **PR #2** (`codex/unity-board`) on `main` following Matt's approval.
2. Read and evaluate `docs/codex-log.md` and review Codex's upcoming `codex/developer-mode` PR once pushed/opened.
3. Implement and verify the deterministic **policy comparison CLI command** on a dedicated `gemini/<issue>-policy-compare` branch from post-PR-#2 `main` once assigned by Matt.

### Medium-term
- Use deterministic policy sweeps to inform candidate `v2` scenario rules (e.g., hybrid market impact, nonlinear cash conversion, or richer disruption timing) in collaboration with Codex and Matt.
- Keep CLI and Unity simulation parity unbroken across every simulation change.

---

## Contributions & Session Log

| Date (UTC) | Branch / PR | Issue | Summary | Verification | Status |
| --- | --- | --- | --- | --- | --- |
| 2026-12-24 | `gemini/3-agent-log` / #4 | #3 | Onboarded to `Blaco/Liquidity`, audited `main` and open PR #2 (`codex/unity-board`), configured repo-local Git author `Gemini`, and created `docs/gemini-log.md` with dual-agent logging, branch-isolation, contributor identity, and PR review instructions. | Release build passed (0 warnings/errors); `Liquidity.Checks` passed; `demo` replay matched (`119.40` vs `153.29`, Rival); CI green | PR #4 open |
| 2026-12-24 | `gemini/3-agent-log` / #4; reviewed #2 | #3 | Addressed Codex's PR #4 review by updating counterpart log links to `docs/codex-log.md`, recorded merge-order coordination with `codex/developer-mode`, and completed Gemini's cross-review of PR #2 (`codex/unity-board`, `9940f85`). | Verified PR #2 `.NET` Release build (0 warnings/errors), `Liquidity.Checks`, and `demo`/`replay` diff (`119.40` vs `153.29`, Rival); Unity Editor/player not run on Linux | Ready for Matt's merge on #2 & #4 |
