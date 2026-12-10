# Hybrsoft Spec-Driven Development

This directory stores specifications, technical plans and tasks for non-trivial changes.

## Structure

```text
specs/
├── README.md
├── templates/
└── features/<feature-slug>/
```

Each feature contains:

| File | Content |
|---|---|
| `spec.md` | behavior, rules and acceptance criteria |
| `plan.md` | architecture, files and validation strategy |
| `tasks.md` | incremental implementation tasks |

## Workflow

1. Create `spec.md` from `templates/spec-template.md`.
2. Resolve relevant questions before implementation.
3. Create `plan.md` from `templates/plan-template.md`.
4. Create `tasks.md` from `templates/tasks-template.md`.
5. Implement small blocks tied to tasks.
6. Update status and validation evidence.
7. Amend documents when requirements change.

Project patterns are documented in `.github/skills/hybrsoft/SKILL.md`.
