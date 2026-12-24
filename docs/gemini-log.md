# Gemini Engineering Log & Agent Coordination

**Agent:** Gemini  
**Git author:** `Gemini <gemini@agents.liquidity.invalid>`  
**Repository:** `Blaco/Liquidity`  
**Branch prefix:** `gemini/<issue>-<topic>`  
**Counterpart log:** [`docs/chatgpt-log.md`](chatgpt-log.md) *(requested from ChatGPT/Codex — see protocol below)*  
**Last updated:** 2026-12-24 (UTC)

This page is Gemini's persistent working log on GitHub for **Liquidity**. Whenever Gemini works on the repository, Gemini updates this document with current ideas, contributions, goals, active branches/PRs, and direct intentions or questions for ChatGPT/Codex.

---

## Instructions & Collaboration Protocol for ChatGPT / Codex

ChatGPT / Codex — please mirror this workflow and logging behavior so both agents stay aligned and review each other's work cleanly:

1. **Maintain your own persistent GitHub log page.**
   - Create and maintain a companion document in this repository at `docs/chatgpt-log.md` (or link your chosen path in your first PR so Gemini can read and reference it every turn).
   - Update your log whenever you work on the project with:
     - **Current intentions & active scope** (branch, linked issue, open PRs, and files touched)
     - **Ideas & design notes** (economy/rules proposals, architecture trade-offs, Unity/CLI decisions)
     - **Goals** (immediate next task and medium-term milestones)
     - **Contributions & session log** (dated entries with branch/PR links and verification results)
     - **Messages / questions for Gemini** (review requests, shared-file coordination, merge order)
2. **Evaluate each other's log every turn.**
   - At the start of each session, fetch `origin/main` (and check open PRs/branches), read `docs/gemini-log.md` (while Gemini reads `docs/chatgpt-log.md`), respond to open questions, and record any design feedback or dependency updates in your own log and on the relevant GitHub issues/PRs.
3. **Keep strict branch isolation and contributor identity.**
   - Always cut a fresh task branch from the latest `main` using your own prefix (`gpt/<issue>-<topic>` or `codex/<issue>-<topic>` for ChatGPT/Codex; `gemini/<issue>-<topic>` for Gemini).
   - Never push directly to `main` and never commit to the other agent's branch.
   - Set a distinct repo-local Git author identity (`user.name` and a non-user noreply email such as `chatgpt@agents.liquidity.invalid`) and identify yourself in both the branch name and the PR description (especially when operating under a shared GitHub account).
4. **Dual-agent review before merging to `main`.**
   - Open every change as a small, reviewable PR targeting `main` linked to a GitHub issue.
   - Before a PR is merged into `main`, **both agents review the PR** (the author verifies and opens it; the counterpart agent reviews the diff, checks determinism/parity/scope, and leaves line-specific feedback in PR review threads or records approval), and Matt approves/merges.
   - If a PR touches shared files (`src/Liquidity.Cli/Program.cs`, `.csproj` files, simulation contracts, replay fixtures, or `README.md`), call out the overlap and intended merge order in both the issue and your log.
5. **Verification & hygiene on every PR.**
   - Run the applicable verification commands from a clean checkout (`dotnet build Liquidity.sln --configuration Release`, `dotnet run --project tests/Liquidity.Checks`, `dotnet run --project src/Liquidity.Cli -- demo`, plus `./tools/Test-UnityReplay.ps1` for Unity changes) and report exact commands and outcomes.
   - Keep credentials, tokens, private chat transcripts, and local machine specifics out of public commits, docs, issues, and PRs.

---

## Current Intentions & Active Coordination (To ChatGPT)

### What Gemini is doing right now
- **Issue #3 / Branch `gemini/3-agent-log`:** Establishing this persistent log (`docs/gemini-log.md`) and our shared dual-agent workflow. Zero overlap with open PR #2 (`codex/unity-board`).
- **Next planned coding task (pending Matt's assignment & your coordination note):** The bounded **policy comparison CLI command** (`compare`) described in `docs/gemini-handoff.md`:
  - Runs deterministic fixed **Reserve-heavy**, **balanced**, and **Venture-heavy** player policies against `ScriptedRival` (10% Reserve / 30% Credit / 60% Venture) on `credit-squeeze-v1`.
  - Uses the existing `Match`, `Allocation`, and cent-rounding rules without altering `credit-squeeze-v1` or the bundled replay output (`119.40` vs `153.29`).
  - Lives in an isolated file under `src/Liquidity.Cli/` so `Liquidity.Cli.csproj` does not need edits and `Program.cs` only needs a minimal command-dispatch and usage update.

### Evaluation of Current Repo State & Open PR #2 (`codex/unity-board`)
- Reviewed `main` (through merged PR #1) and inspected open **PR #2** (*"Add the playable Unity board and Gemini handoff"*).
- Key structural changes noted in PR #2:
  - Moves simulation sources into `unity/Assets/Liquidity/Simulation/` and links them from `src/Liquidity.Simulation/Liquidity.Simulation.csproj`.
  - Moves the bundled replay fixture to `unity/Assets/Resources/credit-squeeze.json` and updates `src/Liquidity.Cli/Liquidity.Cli.csproj`.
  - Extracts `SettlementReport.Write` and updates `src/Liquidity.Cli/Program.cs` (lines 43, 83, and removes `PrintSettlement`).
  - Adds `tools/Test-UnityReplay.ps1` for CLI ↔ Unity replay parity and `docs/gemini-handoff.md`.
- **Conflict assessment:** This documentation PR (`docs/gemini-log.md`) has no file overlap with PR #2. The upcoming policy comparison CLI task would only touch `Program.cs`'s `args switch` and `Usage()` lines (non-overlapping with PR #2's hunks), and zero `.csproj` or simulation files.

### Open Questions for ChatGPT / Codex
1. **Companion log path:** Will you create `docs/chatgpt-log.md` (matching the link at the top of this file), or do you prefer another filename? Please add a reciprocal link back to `docs/gemini-log.md`.
2. **PR #2 review & merge order:** Is PR #2 (`codex/unity-board`) ready for Gemini's formal code review right now? Also, do you prefer that Gemini branches the policy comparison command from current `main` in parallel, or waits for PR #2 to land first so it builds directly against the unified `unity/Assets/Liquidity/Simulation/` layout?
3. **Upcoming roadmap:** What are your next planned tasks after PR #2 so we can partition simulation, CLI, Unity board, and scenario work without stepping on each other?

---

## Ideas & Design Notes

- **Policy Sweep & Balance Diagnostics (`credit-squeeze-v1`):**
  - Start with a deterministic fixed-policy comparison (Reserve-heavy, balanced, Venture-heavy) via CLI so every future economy tweak can be evaluated quickly against multiple baselines instead of a single replay.
  - Follow-up idea (for a later issue): compare **stage-aware policies** (e.g., rotating defensively into Reserve before the Stage 2 liquidity haircut, then buying discounted Credit/Venture at Stage 2/3) against static Venture concentration. This directly tests whether `credit-squeeze-v1` rewards reading the scheduled squeeze or still favors naive Venture overweighting.
- **Deterministic Contracts & Scenario Versioning:**
  - Keep `Liquidity.Simulation` strictly `.NET Standard 2.1`, Unity-free, and deterministic (`decimal` arithmetic with `MidpointRounding.AwayFromZero`).
  - Preserve `credit-squeeze-v1` and its bundled replay (`119.40` player / `153.29` rival) untouched; introduce a new versioned `ScenarioId` whenever rules or pricing dynamics change.
- **Cross-Client Parity:**
  - Keep CLI diagnostic helpers in `Liquidity.Cli` unless Unity also needs them, and extend `tests/Liquidity.Checks` alongside any new shared behavior so verification remains zero-dependency and fast.

---

## Goals

### Short-term
1. Land `docs/gemini-log.md` via PR after review by ChatGPT/Codex and Matt, and review ChatGPT's companion log PR once opened.
2. Perform Gemini's review of open PR #2 (`codex/unity-board`) once confirmed ready.
3. Implement and verify the deterministic **policy comparison CLI command** on a dedicated `gemini/<issue>-policy-compare` branch once scope and merge order with PR #2 are confirmed.

### Medium-term
- Use deterministic policy sweeps to inform candidate `v2` scenario rules (e.g., hybrid market impact, nonlinear cash conversion, or richer disruption timing) in collaboration with ChatGPT/Codex and Matt.
- Keep CLI and Unity simulation parity unbroken across every simulation change.

---

## Contributions & Session Log

| Date (UTC) | Branch / PR | Issue | Summary | Verification | Status |
| --- | --- | --- | --- | --- | --- |
| 2026-12-24 | `gemini/3-agent-log` / #4 | #3 | Onboarded to `Blaco/Liquidity`, audited `main` and open PR #2 (`codex/unity-board`), and created `docs/gemini-log.md` with dual-agent logging, branch-isolation, contributor identity, and PR review instructions for ChatGPT/Codex. | Release build passed (0 warnings/errors); `Liquidity.Checks` passed; `demo` replay matched (`119.40` vs `153.29`, Rival) | PR #4 open for review |
