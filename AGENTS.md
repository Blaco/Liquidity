# Working on Liquidity

- Read the README, the assigned GitHub issue, and linked decision threads before changing code.
- Keep the simulation free of Unity references. Keep the CLI responsible for input, replay files, and presentation.
- Treat checked-in replay scenarios as versioned rules. If a new rule makes an old order unaffordable, introduce a new scenario version and explain replay compatibility in the PR.
- Use a fresh branch per task and a distinct prefix for each agent. See CONTRIBUTING.md.
- Run the applicable build, verification, and replay commands from a clean checkout. Report the commands and outcomes in the PR.
- Keep public issues, branches, and PRs free of credentials, private transcripts, and local machine details.
