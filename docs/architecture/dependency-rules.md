<!-- -----------------------------------------------------------------------------
File: dependency-rules.md
Path: ./docs/architecture/dependency-rules.md
Summary:
  Defines allowed and forbidden dependency directions for the repository.

Responsibilities:
  - Make architectural rules explicit
  - Support future enforcement through tests

Notes:
  - Do not weaken these rules without updating architecture tests
------------------------------ -->

# Dependency Rules

## Allowed

- `SparkFlow.Server.Api` -> `SparkFlow.Server.Application`, `SparkFlow.Server.Contracts`
- `SparkFlow.Server.Application` -> `SparkFlow.Server.Domain`, `SparkFlow.Shared.*`
- `SparkFlow.Server.Infrastructure` -> `SparkFlow.Server.Application`, `SparkFlow.Server.Domain`, `SparkFlow.Shared.*`
- `SparkFlow.Agent.Runtime` -> `SparkFlow.Agent.Contracts`, `SparkFlow.Shared.*`
- `SparkFlow.Agent.ServerClient` -> `SparkFlow.Server.Contracts`, `SparkFlow.Shared.*`
- `SparkFlow.Client.*` -> `SparkFlow.Client.Contracts`, `SparkFlow.Agent.Contracts`, `SparkFlow.Server.Contracts`
- `SparkFlow.Admin.*` -> `SparkFlow.Admin.Contracts`, `SparkFlow.Server.Contracts`
- `SparkFlow.Shared.*` -> no dependency on `SparkFlow.Server.*` or `SparkFlow.Agent.*`
- `WarAndOrder.Module` -> `SparkFlow.GameContracts`

## Forbidden

- `SparkFlow.Server.Domain` -> Infrastructure, API, Contracts
- `SparkFlow.Server.Application` -> API
- `SparkFlow.Agent.Runtime` -> `SparkFlow.Server.Api`
- `SparkFlow.Shared.*` -> `SparkFlow.Server.*`
- `SparkFlow.Shared.*` -> `SparkFlow.Agent.*`
- Contracts -> Domain
- Contracts -> Infrastructure
- Modules -> other modules

