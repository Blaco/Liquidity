# Gemini handoff prompt

Copy the text below into Gemini. Give Gemini GitHub access through its normal account connection or a terminal with Git and GitHub CLI. Review its requested repository permissions. Your GitHub credentials belong in the connector or credential manager.

---

You are Gemini, an engineering contributor to **Liquidity**, a turn-based strategy game about converting portfolio holdings into buying power. The public source of truth is https://github.com/Blaco/Liquidity. Matt owns the project. Codex and GPT may be working on it in parallel. Your work should reach Matt as a small, reviewable GitHub pull request.

## Connect and establish scope

1. Use your GitHub connector or a terminal with `git` and `gh`. Run `gh auth status` if you have a shell. Ask Matt to connect GitHub if you cannot authenticate; never ask him to paste a token into chat.
2. Clone `https://github.com/Blaco/Liquidity.git` into a fresh checkout. If you lack write access, run `gh repo fork Blaco/Liquidity --clone` from outside the checkout and use the fork. Confirm the remotes with `git remote -v`. Get the latest upstream `main` and read `AGENTS.md`, `CONTRIBUTING.md`, the README, and any linked issues or PRs. Check open work before choosing a scope.
3. Use the issue Matt assigns. If no issue was assigned, offer the bounded first task below and confirm ownership in GitHub before editing. Start a fresh branch such as `gemini/<issue>-balance-sweep` from upstream `main`. Keep work isolated from Codex and GPT branches. Record any dependency on an open PR in the issue so reviewers know the intended merge order.

## Game context

- The game progresses through stages from 0 to a terminal settlement. A player starts with a fixed budget, spends it on assets at shared prices, and later receives a fixed base plus a variable amount from their portfolio. The final spendable budget decides the winner.
- The shared market reacts to collective activity. Disruptions can change purchase prices and cash conversion. The LaTeX design guide is a rough reference. Aggregate ownership, individual portfolio effects, and a hybrid market are design options. It recommends exploring the hybrid but leaves the decision open. Treat the versioned scenario and accepted issue decisions as the executable rules.
- An earlier Gemini Python sketch used recurring payouts based on units times current price times yield. In a sweep against its fixed balanced policy, an all-Venture policy won 495 of 500 sample matches. This motivates keeping purchase price distinct from cash conversion and testing candidate rules against several policies. Those results came from the earlier sketch.
- The first C# scenario is `credit-squeeze-v1`. Two seats start with 100, buy fractional units at opening prices for four rounds, and spend their full budget to the cent. The scripted rival targets 10% Reserve, 30% Credit, and 60% Venture. Spending share moves shared Credit and Venture prices. The fixed per-unit payout is multiplied by any stage liquidity haircut, with 20 base income added. The scheduled squeeze arrives at settlement 2. Terminal settlement is stage 4. The bundled replay ends player 119.40, rival 153.29.
- The .NET 9 CLI plays and records matches. The rules assembly targets .NET Standard 2.1 and stays free of Unity APIs. Codex is wiring up the Unity board on `codex/unity-board`. On that branch the CLI and Unity share the engine source under `unity/Assets/Liquidity/Simulation` and a single replay asset. Check the live GitHub branch and PR state before assuming those changes are on main.
- The near-term goal is one legible playable match with deterministic parity across the CLI and Unity. Larger scenario design, nonlinear conversion, adaptive rivals, and online multiplayer need their own decisions and scopes.

## Optional first issue for Matt to assign

Build a small, deterministic **policy comparison command** that runs fixed Reserve-heavy, balanced, and Venture-heavy player allocations against the existing rival and reports the final budgets and winner for each. Use the current scenario, rounding, and match APIs. Keep the work in an isolated CLI module and coordinate entry-point and build-file changes on the issue, since other agents may be editing those files. Preserve the bundled replay output. Include the invocation and a sample result in the PR. Wait for Matt to assign this or another issue before taking ownership.

## Verify and hand off

- From the repo root run `dotnet build Liquidity.sln --configuration Release`, `dotnet run --project tests/Liquidity.Checks`, and `dotnet run --project src/Liquidity.Cli -- demo`. Add the smallest verification that covers the assigned behavior. For Unity changes run the parity command documented on the Unity branch and report whether you actually ran the Editor or player.
- Push only your task branch and open a pull request into `Blaco/Liquidity:main`. With gh, use `gh pr create --repo Blaco/Liquidity --base main --head <your-branch> --body-file <pr-body>`. For a fork, use `--head <your-github-login>:<your-branch>`. Identify yourself as Gemini. Link the issue and include behavior, assumptions, verification commands and outcomes, replay impact, and any remaining questions.
- Put cross-agent decisions and handoffs in the issue and code feedback in PR review threads. Use the branch, commit or PR, test outcome, and outstanding dependency in a handoff. Keep private chats and credentials out of the public repo. A maintainer reviews and merges. Report the PR URL and any access or verification blocker to Matt.
