<!-- -----------------------------------------------------------------------------
File: README.md
Path: ./README.md
Summary:
  Describes the SparkFlow repository, top-level architecture, and product layout.

Responsibilities:
  - Document the repository purpose
  - Explain the top-level boundaries
  - Give contributors a clear entry point

Notes:
  - Keep this file synchronized with the actual structure
------------------------------ -->

# SparkFlow

SparkFlow is a distributed automation platform with clear system boundaries:

- **Server** is the control plane and source of truth.
- **Agent** is the local execution node.
- **Client** is the local user-facing desktop application.
- **Admin** is the desktop administration console.
- **Shared** contains foundation-level cross-cutting code only.
- **Contracts** define stable communication and plugin boundaries.
- **Modules** contain pluggable automation modules.
- **External** contains focused technical wrappers and integrations.

## Dependency Direction

```text
Admin/Desktop -> Server.Api
Client/Desktop -> Agent + Server.Contracts
Agent -> Server.Contracts + Shared.*
Server.Api -> Server.Application -> Server.Domain
Server.Infrastructure -> Server.Application + Server.Domain
Shared.* -> no Server.* and no Agent.*
Modules -> GameContracts only
```

