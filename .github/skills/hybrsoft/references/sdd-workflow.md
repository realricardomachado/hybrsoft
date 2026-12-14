# Spec-Driven Development Workflow

## Structure

```text
specs/
├── README.md
├── templates/
│   ├── spec-template.md
│   ├── plan-template.md
│   └── tasks-template.md
└── features/
    └── <feature-slug>/
        ├── spec.md
        ├── plan.md
        └── tasks.md
```

Use one folder per feature. Use a stable kebab-case feature name independent of branch names.

## Specification

Create `spec.md` before planning implementation.

Include:

- context and problem;
- objective;
- out of scope;
- actors;
- Given/When/Then scenarios;
- functional requirements;
- non-functional requirements;
- business rules;
- measurable acceptance criteria;
- dependencies;
- risks;
- open questions.

Do not use implementation classes as requirements unless they are explicit constraints.

## Technical Plan

Create `plan.md` after open questions are resolved or recorded.

Include:

- projects and files affected;
- dependencies between layers;
- database and migration changes;
- ViewModels and XAML changes;
- resources and localization;
- validation strategy;
- alternatives considered;
- compatibility and rollback.

## Tasks

Create `tasks.md` with small, verifiable tasks.

Each task should contain:

- checkbox status;
- expected result;
- affected files;
- dependencies;
- validation.

## Full SDD

Use full SDD for:

- new features;
- data model changes;
- navigation changes;
- API changes;
- changes spanning several projects.

It is not required for spelling fixes, purely cosmetic adjustments or small behavior-preserving refactors.

## During Implementation

- Mark tasks complete as work is verified.
- Record technical decisions in the plan.
- Update acceptance criteria if requirements change.
- Record build/test/manual-validation evidence.
- Record limitations and unresolved issues.
- Keep completed feature `spec.md`, `plan.md`, and `tasks.md` as versioned project documentation when the feature uses full SDD; mark manual validation and deployment outcomes accurately rather than leaving stale "pending" status.
- When the user confirms end-to-end manual validation or database publication, record that as user-reported evidence and distinguish it from validation performed by the coding agent.
