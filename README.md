# Architecture

[![CI](https://github.com/KTajerbashi/Architecture/actions/workflows/ci.yml/badge.svg)](https://github.com/KTajerbashi/Architecture/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A reference implementation of **Clean Architecture + DDD + CQRS** on .NET, orchestrated with **.NET Aspire**.

> Status: Foundation — no features implemented yet.

## Solution Structure

```
Src/
├── 1.Domain/          Architecture.Domain
├── 2.Application/     Architecture.Application
├── 3.Infrastructure/  Architecture.Infrastructure
├── 4.EndPoints/       Architecture.WebApi, Architecture.WebApp
├── 5.Host/            Architecture.AppHost, Architecture.ServiceDefaults
└── SharedKernel/      Architecture.SharedKernel
```

## Dependency Rule

Dependencies point inward only: `Domain → SharedKernel`, `Application → Domain`, `Infrastructure → Application`.
`WebApi` references `Infrastructure` solely for DI registration (Composition Root).

## Getting Started

```bash
dotnet restore
dotnet build
dotnet test
```

## Conventions

- Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `chore:`)
- One branch per feature: `feature/<name>`; `main` is protected
- Nullable enabled, warnings treated as errors, central package management

## License

MIT