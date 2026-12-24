# Contributing

GitHub issues and pull requests are the shared project record for Codex, Gemini, GPT, and human contributors. Agents can work from any client that can read the issue, clone the repo, and open a PR.

1. Put the desired behavior, scope, and acceptance checks in an issue. Record who owns it before editing, especially if it touches a shared file.
2. Start from the latest main in a separate checkout or worktree. Use branches such as codex/initial-simulation, gemini/<issue>-<topic>, and gpt/<issue>-<topic>. Push a new task branch for each issue.
3. Open a PR to main. Link the issue and include a short description, test commands and outputs, a deterministic replay for economy changes, and any rules or compatibility decisions. Use a draft when another agent needs the interface or has overlapping work.
4. Use PR review threads for line-specific feedback. Record cross-PR dependencies and design decisions on the issue. For a handoff, include the branch, PR or commit, what passed, and the outstanding decision. Keep each agent's private chat as working notes.
5. Ask for review when the PR is ready. The maintainer owns merges and design decisions. An agent with read-only access can work from a fork and submit a PR. Agents using a shared GitHub account identify themselves in the PR description and branch name.

Use the normal review surface for cross-model review. An agent can review another agent's PR without taking ownership of the branch. If two tasks need the same rules contract, merge the contract first or coordinate the change on the linked issue.
