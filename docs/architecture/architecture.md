<!-- -----------------------------------------------------------------------------
File: architecture.md
Path: ./docs/architecture/architecture.md
Summary:
  Captures the system architecture, ownership boundaries, and dependency direction.

Responsibilities:
  - Document the professional structure
  - Explain what each area owns
  - Capture architecture rules in one place

Notes:
  - Mirror architecture tests and code review policy
------------------------------ -->

# SparkFlow Architecture

## System Boundaries

- **Server** owns global authority, policy, approval, licensing, sessions, and monitoring.
- **Agent** owns local execution, runtime orchestration, machine health, emulator integration, and resilience.
- **Client** is the local end-user desktop experience.
- **Admin** is the administration and observability desktop experience.
- **Shared** contains only stable foundations.
- **Contracts** define communication and plugin edges.
- **External** contains focused technical wrappers.

## Naming

The project uses a professional role-based convention:

- `SparkFlow.Admin.*`
- `SparkFlow.Client.*`
- `SparkFlow.Agent.*`
- `SparkFlow.Server.*`
- `SparkFlow.Shared.*`
- `SparkFlow.External.*`
- `SparkFlow.Infrastructure.*`

## Architectural Goal

Keep the codebase:

- maintainable
- scalable
- testable
- easy to reason about
- safe from layer leakage

## Product Plans

- See `docs/architecture/war-and-order-product-plan.md` for the practical MVP-to-production plan for the War and Order product path.

