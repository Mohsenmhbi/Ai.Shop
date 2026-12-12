# Claude Code — Context & Harness Engineering in .NET

A practical experiment in designing a controlled, observable, and token-efficient development environment for AI agents using Claude Code and .NET.

## Motivation

As a Software Architect, my main concerns when working with AI agents were:

- Managing token consumption and operational costs.
- Maintaining code quality and architectural consistency.
- Automating deterministic and repetitive operations.
- Controlling agent permissions and preventing dangerous actions.
- Providing autonomy within well-defined boundaries.

The goal is not to restrict the agent's problem-solving capabilities, but to design an environment where it can operate safely and efficiently.

## Engineering Approach

This project explores the following concepts:

- Context Engineering
- Harness Engineering
- Architecture Governance
- Feedback Loops
- Observability
- Context Isolation
- Safe Agent Autonomy

## Project Structure

```text
Shop/
├── .claude/
│   ├── agents/
│   │   └── ef-reviewer.md
│   ├── hooks/
│   │   ├── block-dangerous.ps1
│   │   ├── build-changed.ps1
│   │   ├── format-file.ps1
│   │   └── instructions-log.ps1
│   ├── output-styles/
│   │   └── persian.md
│   ├── rules/
│   │   ├── api.md
│   │   ├── domain.md
│   │   ├── ef-core.md
│   │   └── tests.md
│   ├── skills/
│   │   ├── add-endpoint/
│   │   │   └── SKILL.md
│   │   └── add-migration/
│   │       └── SKILL.md
│   ├── instructions.log
│   ├── settings.json
│   └── settings.local.json
├── src/
│   ├── BuildingBlocks/
│   └── Services/
├── tests/
├── .editorconfig
├── .env
├── .mcp.json
├── CLAUDE.md
├── Directory.Build.props
└── Shop.slnx
```

## 1. Context Engineering

Instead of loading every project instruction into the context at the beginning of a session, instructions are organized according to their scope and purpose.

| Component | Responsibility | Loading Strategy |
|---|---|---|
| CLAUDE.md | Fundamental project instructions | Session startup |
| Rules without paths | General project rules | Session startup |
| Path-based Rules | Layer-specific instructions | When relevant files are accessed |
| Skills | Specialized workflows | On demand |
| Subagents | Specialized tasks | Independent context |
| Output Styles | Response language and structure | When selected |

### Path-based Rules

Architecture-specific instructions are separated by responsibility:

- Domain rules
- API rules
- Entity Framework Core rules
- Testing rules

This approach aims to avoid loading irrelevant instructions and reduce unnecessary context consumption.

### Rules vs. Skills

Rules define the constraints and conventions that should be respected.

Skills provide specialized knowledge and reusable workflows for performing specific tasks.

For example:

- A Domain Rule defines architectural dependency constraints.
- An Endpoint Skill describes the workflow for implementing a new endpoint.
- A Migration Skill describes the workflow for creating an EF Core migration.

## 2. Harness Engineering

Deterministic operations should not depend on the AI agent's judgment when they can be handled programmatically.

This project uses PowerShell-based Hooks to automate such operations.

| Hook | Responsibility |
|---|---|
| format-file.ps1 | Formats the modified file |
| build-changed.ps1 | Identifies changes and targets affected projects |
| block-dangerous.ps1 | Blocks configured dangerous operations |
| instructions-log.ps1 | Records instruction-loading events |

### Targeted Formatting

Instead of repeatedly asking the agent to follow formatting conventions, a Hook formats the modified file.

This helps maintain consistent formatting, whitespace, and code readability without unnecessarily processing the entire solution.

### Targeted Build and Test

Rather than building and testing the entire solution after every modification, the workflow aims to identify affected projects and execute relevant validation operations.

The objective is to reduce unnecessary execution time and context consumption.

### Preventive Controls

Potentially dangerous operations are checked before execution.

Critical restrictions should be enforced through executable controls rather than relying exclusively on natural-language instructions.

## 3. Observability & Feedback Loops

Defining instructions is not enough. Their behavior must also be observable.

The instruction-loading Hook records relevant events in:

```text
.claude/instructions.log
```

This makes it possible to investigate which instruction files were loaded and when.

Claude Code commands used during the experiments:

```text
/cost
/context
```

The validation workflow consists of:

1. Inspecting the initial context.
2. Modifying a file in a specific architectural layer.
3. Reviewing instruction-loading logs.
4. Inspecting the updated context.
5. Evaluating whether the expected rules were loaded.
6. Refining the configuration when necessary.

Instruction-loading events confirm that instructions were made available to the model, not that the model necessarily followed them.

## 4. Security & Governance

Agent permissions are configured through:

```text
.claude/settings.json
.claude/settings.local.json
```

Three permission policies are used:

| Policy | Responsibility |
|---|---|
| Allow | Permit approved operations |
| Deny | Restrict prohibited operations |
| Ask | Require explicit user approval |

Sensitive configuration is stored locally in `.env`.

Real secrets, local settings, and sensitive logs should not be committed to source control.

Permission rules and preventive Hooks provide additional controls, but they should not be considered a replacement for operating-system permissions, sandboxing, or least-privilege credentials.

## 5. Context Isolation

A specialized Subagent is defined for Entity Framework Core code reviews.

```text
.claude/agents/ef-reviewer.md
```

The objective is to perform specialized reviews in an independent context without introducing unnecessary review details into the primary conversation.

Potential review areas include:

- Query efficiency
- Database access patterns
- Tracking behavior
- N+1 queries
- Transaction boundaries
- Maintainability

Subagents have their own context and token consumption. Context isolation does not automatically guarantee lower total costs.

## 6. Output Styles

A custom Output Style is defined in:

```text
.claude/output-styles/persian.md
```

It provides consistent response formatting, language, and presentation preferences without repeating the same instructions in every prompt.

## 7. Configuration Strategy

| Configuration | Scope |
|---|---|
| settings.json | Shared project configuration |
| settings.local.json | Developer-specific configuration |
| CLAUDE.md | Shared project instructions |
| .env | Local sensitive configuration |
| .mcp.json | External tool integration |
| .editorconfig | Code formatting conventions |

## Design Philosophy

### Safe Autonomy

The objective is to balance agent autonomy with governance.

Over-constraining an agent reduces its ability to explore solutions. Providing unrestricted access, however, introduces unnecessary operational and security risks.

The preferred approach is to define reliable boundaries while preserving freedom inside those boundaries.

### Instructions vs. Enforcement

There is an important distinction between asking an agent to respect a rule and designing an environment that enforces it.

Use:

- Rules to communicate architectural expectations.
- Skills to provide reusable workflows.
- Hooks to automate deterministic operations.
- Permissions to control available actions.
- Subagents to isolate specialized tasks.
- Logs to observe and evaluate behavior.

The agent should focus on reasoning and problem-solving, while deterministic operations should be delegated to appropriate tools.

## Technology Stack

- .NET
- C#
- ASP.NET Core
- Entity Framework Core
- PowerShell
- Claude Code

## Future Improvements

- Architecture Fitness Functions
- Automated Architecture Tests
- Dependency Boundary Validation
- CI/CD Governance
- Token Consumption Benchmarking
- Build and Test Dependency Analysis
- Automated Security Validation
- Agent Evaluation and Regression Testing

## References

This implementation was inspired by the official Anthropic Claude Code documentation.

https://code.claude.com/docs

## Final Thoughts

AI-assisted software development is not only about designing better prompts.

It is also about designing the environment in which AI agents operate.

The goal is to create a development environment that is:

- Controlled
- Observable
- Maintainable
- Token-conscious
- Repeatable
- Secure by design

**Define reliable boundaries, enforce critical constraints, and give agents room to solve problems.**
