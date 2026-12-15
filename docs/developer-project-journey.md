# EmployeeMgmt: Project Journey and Developer Workflow

This note explains the order used to build EmployeeMgmt and gives a reproducible order for starting a similar .NET project. It combines the repository's commit history with the project notes in `TODO_DETAILS.md`; shell history was not committed, so setup commands below are equivalent commands, not a claim that every command was typed exactly this way.

## What I did, from the beginning

1. **Installed and checked the .NET SDK.** The project notes record .NET SDK `10.0.403`.
2. **Initialized the Git repository.** The project notes record Git initialization, a `.gitignore`, a README, adding the GitHub remote, and pushing the work.
3. **Created the initial solution and projects.** The first scaffold contained:
   - `EmployeeMgmt.slnx` — the solution.
   - `src/EmployeeMgmt.App` — a console application.
   - `src/EmployeeMgmt.Core` — a class library.
   - `tests/EmployeeMgmt.Tests` — an xUnit test project.
   - The app and test projects reference Core.
4. **Started with the console entry point.** The first committed `Program.cs` printed `Hello, World!`. The next exercise expanded it into a small employee console application.
5. **Added the first employee model and behavior.** The Week 1 project notes describe an employee with `Id`, `Name`, `Department`, `Salary`, and `HireDate`, plus add, find, print, and average-salary operations. The notes do not list `Email`; the current checked-in model and API also do not have an Email field.
6. **Moved from a simple example to a domain model.** The placeholder `Class1.cs` was replaced with Employee, Manager, Contractor, Department, repository interfaces, and an in-memory repository. The console app then demonstrated inheritance, polymorphism, encapsulation, records, and exceptions.
7. **Added query and test coverage.** LINQ helpers and xUnit tests were introduced, followed by async/cancellation support and broader normal, boundary, and invalid-input tests.
8. **Practiced regression testing.** An off-by-one defect in `GetTopN` was introduced, captured by a regression test, and fixed.
9. **Completed the Week 1 learning evidence.** The repository added a Gate 1 walkthrough, knowledge check, LeetCode log, and consolidated TODO/interview notes.
10. **Built the Week 2 Web API on a feature branch.** The branch is `week-2-dot-learning`. The work added employee/department REST endpoints, layered services, dependency injection, middleware, SQLite/EF Core and a migration, request validation, JWT authentication/authorization, integration tests, HTTP examples, and setup/architecture documentation.

### Task-by-task Week 2 commits

| Commit | Work |
| --- | --- |
| `5111115` | Task 1 — REST CRUD API and OpenAPI |
| `b120070` | Task 2 — DI, middleware, and configuration |
| `bfd599a` | Task 3 — EF Core persistence and layered services |
| `5991a76` | Task 4 — JWT authentication and authorization |
| `13de0cc` | Task 5 — tests, documentation, and delivery |

## Recommended order for starting a .NET project

### 1. Confirm the tools and make a workspace

Install the supported .NET SDK, Git, and an editor. Check the SDK before creating projects:

```bash
dotnet --info
git --version
mkdir EmployeeMgmt
cd EmployeeMgmt
```

### 2. Initialize Git before substantial coding

```bash
git init
dotnet new gitignore
```

Create the initial solution and project skeleton, then make the first commit. If the repository already exists on GitHub, add its remote and push the initial branch after committing.

### 3. Create a solution with separate app, domain, and test projects

For the same console-first structure used here:

```bash
dotnet new sln -n EmployeeMgmt
dotnet new console -n EmployeeMgmt.App -o src/EmployeeMgmt.App
dotnet new classlib -n EmployeeMgmt.Core -o src/EmployeeMgmt.Core
dotnet new xunit -n EmployeeMgmt.Tests -o tests/EmployeeMgmt.Tests

dotnet sln EmployeeMgmt.slnx add src/EmployeeMgmt.App/EmployeeMgmt.App.csproj
dotnet sln EmployeeMgmt.slnx add src/EmployeeMgmt.Core/EmployeeMgmt.Core.csproj
dotnet sln EmployeeMgmt.slnx add tests/EmployeeMgmt.Tests/EmployeeMgmt.Tests.csproj
dotnet add src/EmployeeMgmt.App/EmployeeMgmt.App.csproj reference src/EmployeeMgmt.Core/EmployeeMgmt.Core.csproj
dotnet add tests/EmployeeMgmt.Tests/EmployeeMgmt.Tests.csproj reference src/EmployeeMgmt.Core/EmployeeMgmt.Core.csproj
dotnet restore
dotnet build
dotnet test
```

The solution's `.slnx` extension is used by this repository and current .NET tooling. If your SDK creates a `.sln` instead, use that generated solution filename in the `dotnet sln` commands.

### 4. Start with a small, runnable vertical slice

1. Leave a simple `Program.cs` that proves the project builds and runs.
2. Define the first model with only the fields required by the task.
3. Add a few records in memory and implement create/read behavior.
4. Run the program and check its output before adding more concepts.
5. Move domain types and business rules into the Core class library as the example grows; keep `Program.cs` focused on wiring the demo rather than holding all model and repository code.

For an initial employee exercise, a model might start with `Id`, `Name`, and `Email` if those are the actual requirements. Add fields such as `Department`, `Salary`, or `HireDate` only when the domain needs them. In this repository's committed Week 1 notes, the first listed model uses Department, Salary, and HireDate; Email is not in the tracked model.

### 5. Add behavior and tests together

After the basic model works:

1. Add validation and business methods.
2. Add interfaces and repository/service boundaries when there is a real second implementation or clear separation need.
3. Add tests for normal behavior, boundary cases, and invalid input.
4. Add async operations only where I/O or cancellation makes sense.
5. Re-run `dotnet build` and `dotnet test` after each coherent change.

### 6. Add Web API capabilities in layers

When the project needs HTTP endpoints, keep the existing domain useful and add projects according to responsibility:

```text
API (controllers, middleware, authentication)
  -> Application (contracts, validation, business services)
  -> Infrastructure (EF Core, repositories, migrations)
  -> Core (domain)
```

Implement in this order: CRUD/status codes and OpenAPI; DI and middleware; request validation and centralized errors; database context, relationship, migrations, and filtering; authentication/authorization; then integration tests and setup documentation. Keep secrets in local environment configuration or a secret manager, never in committed settings.

### 7. Commit completed tasks, not unfinished experiments

Before each task commit:

```bash
git status
dotnet build
dotnet test
git add <the-files-for-this-task>
git commit -m "Task N - short description"
```

Use a branch name that Git accepts. Git branch names cannot contain spaces, so the requested “week 2 dot learning” name is recorded as `week-2-dot-learning`.

## Current project structure

```text
EmployeeMgmt.slnx
src/
  EmployeeMgmt.App/             # Original console learning app
  EmployeeMgmt.Core/            # Employee and Department domain
  EmployeeMgmt.Application/     # Services, contracts, store abstractions
  EmployeeMgmt.Infrastructure/  # EF Core, SQLite, migrations
  EmployeeMgmt.Api/             # ASP.NET Core API, middleware, JWT
tests/
  EmployeeMgmt.Tests/           # Unit and API integration tests
docs/
  architecture.mmd
  developer-project-journey.md
  employee-api.http
  request-pipeline.mmd
```

For running the current API and applying its migration, follow the commands in the repository's root `README.md`.
