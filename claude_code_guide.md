# Claude Code Mastery Guide

This guide is designed to help you leverage the full power of the Claude Code CLI while building the **SecResearch Agentic Monolith**.

---

## 🚀 Core Concepts

### 1. Plan Mode (`--permission-mode plan`)
**When to use:** Before writing any code. Use it for architectural design, exploring a new codebase, or when you need to analyze multiple files without accidentally changing them.
*   **Behavior:** Read-only. Claude can use `Read`, `Glob`, `Grep`, etc., but *cannot* use `Edit`, `Write`, or `Bash`.
*   **Workflow:** 
    1. Start in Plan Mode: `claude --permission-mode plan`
    2. Iteratively refine your implementation plan.
    3. Once approved, exit Plan Mode and switch to an execution mode (like `AskIf` or `Auto-Accept`) to write the code.

### 2. Skills (Slash Commands)
**What they are:** Deterministic triggers for specific behaviors.
*   **Built-in Skills:** 
    *   `/help`: Get help.
    *   `/tasks`: View your current task list.
    *   `/compact`: Summarize the conversation to save context.
    *   `/doctor`: Run diagnostics to fix environment issues.
*   **Custom Skills:** You can create your own by adding a `SKILL.md` file in `.claude/skills/`. These are perfect for project-specific repetitive tasks (e.g., `/run-tests` or `/generate-boilerplate`).

### 3. MCP (Model Context Protocol)
**What it is:** The "hands" of Claude. It allows Claude to connect to external data and tools.
*   **Usage in this project:** We will use MCP to connect Claude to your **PostgreSQL** database. This will allow the agent to actually query your tables to verify data or run analysis scripts.
*   **Common Command:** `claude mcp add --transport stdio <name> -- <command>`
*   **Project Scoping:** Define your MCP servers in a `.mcp.json` file within your project directory to ensure they are available to anyone working on the repo.

---

## 🛠️ Pro-Tips for Efficiency

### Prompting & Interaction
*   **Be Specific, Not Verbose:** Instead of "Fix the bug," say "Fix the null reference exception in `FilingService.cs:42`."
*   **Use Task Management:** Always use the `/tasks` tool to keep track of multi-step implementations. This prevents the agent from losing its way during long sessions.
*   **The "Verification" Loop:** After Claude writes code, always ask it to:
    1. "Run the relevant tests."
    2. "Verify the file structure matches the plan."

### Security & Safety
*   **Least Privilege:** Start in `Plan Mode` by default. Only grant `Write` or `Bash` permissions when you are ready to commit to an implementation.
*   **Environment Variables:** Never hardcode secrets (like SEC API keys or DB passwords). Use environment variables and refer to them in your `.mcp.json` or `.env` files.

---

## 📋 Quick Reference Cheat Sheet

| Goal | Command / Method |
| :--- | :--- |
| **Analyze without changing** | `claude --permission-mode plan` |
| **One-shot command** | `claude -p "Your prompt here"` |
| **Check environment/setup** | `/doctor` |
| **List/Manage tasks** | `/tasks` |
| **Summarize history** | `/compact` |
| **Add an external tool** | `claude mcp add ...` |
| **Work in isolated branch** | `claude --worktree` |

---

*Created for the SecResearch Agentic Monolith project.*
