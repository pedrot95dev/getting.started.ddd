# Getting Started - Domain Driven Design

Course project from [Dometrain](https://dometrain.com) — Getting Started with Domain-Driven Design.

## Projects

### dome-gym

A gym management platform built with DDD principles, organized into bounded contexts:

- **GymManagement** — Gym and room administration (API, Application, Domain, Infrastructure, Contracts)
- **SessionReservation** — Session scheduling and participant reservations
- **UserManagement** — User profiles and authentication
- **SharedKernel** — Shared domain primitives across bounded contexts

Each bounded context follows Clean Architecture with layers: Api, Application, Domain, Infrastructure, and Contracts.

### getting.started.ddd

Scratch/sandbox project for DDD experimentation.

## Tech Stack

- .NET 7
- C#
- xUnit (unit tests)

## Getting Started

```bash
# Restore and build a bounded context
cd dome-gym/GymManagement
dotnet restore
dotnet build

# Run tests
dotnet test
```
