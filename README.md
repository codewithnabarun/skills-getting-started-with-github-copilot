# Getting Started with GitHub Copilot

<img src="https://octodex.github.com/images/Professortocat_v2.png" align="right" height="200px" />

Hey codewithnabarun!

Mona here. I'm done preparing your exercise. Hope you enjoy! 💚

Remember, it's self-paced so feel free to take a break! ☕️

[![](https://img.shields.io/badge/Go%20to%20Exercise-%E2%86%92-1f883d?style=for-the-badge&logo=github&labelColor=197935)](https://github.com/codewithnabarun/skills-getting-started-with-github-copilot/issues/1)

## SonarQube Integration Reference

For SonarQube Cloud setup and maintenance steps, see:

- [SONARQUBE_INTEGRATION_README.md](SONARQUBE_INTEGRATION_README.md)

## Black Duck Integration Reference

For Black Duck setup and maintenance steps, see:

- [BLACKDUCK_INTEGRATION_README.md](BLACKDUCK_INTEGRATION_README.md)

## Polaris Integration Reference

For Polaris setup and maintenance steps, see:

- [POLARIS_INTEGRATION_README.md](POLARIS_INTEGRATION_README.md)

## MCP Setup: GitHub Issue Context (VS Code on Windows)

This workspace now includes `.vscode/mcp.json` with a GitHub MCP server named `github-issues`.

### 1) Set your PAT in PowerShell

Use a GitHub PAT that can read issues in your target org repositories.

```powershell
[Environment]::SetEnvironmentVariable("GITHUB_MCP_PAT", "<YOUR_PAT>", "User")
$env:GITHUB_MCP_PAT = [Environment]::GetEnvironmentVariable("GITHUB_MCP_PAT", "User")
```

Close and reopen VS Code after setting the user-level variable.

### 2) Start and trust the MCP server

1. Open Copilot Chat in Agent mode.
2. Run the command palette action `MCP: List Servers`.
3. Select `github-issues` and start it if not started.
4. Accept the trust prompt when VS Code asks.

### 3) Validate issue context access

Use prompts that explicitly scope to your organization repositories.

Example prompts:

- "Use MCP tools to list open issues in OWNER/REPO sorted by most recently updated."
- "Use MCP tools to summarize issue #123 in OWNER/REPO, including labels, assignees, and blockers."

### Security defaults in this config

- Read-only mode is enabled via `X-MCP-Readonly: true`.
- Toolsets are narrowed to `context,issues,repos,users`.
- PAT is read from environment variable `GITHUB_MCP_PAT` and not stored in this repo.

### Important note on org/repo restrictions

GitHub MCP configuration does not provide a strict server-side repository allow-list in `mcp.json`.
To keep scope tight:

- Use a PAT with the minimum repository access needed.
- Explicitly name `OWNER/REPO` in prompts.
- Keep read-only mode enabled unless write operations are required.

---

&copy; 2025 GitHub &bull; [Code of Conduct](https://www.contributor-covenant.org/version/2/1/code_of_conduct/code_of_conduct.md) &bull; [MIT License](https://gh.io/mit)

