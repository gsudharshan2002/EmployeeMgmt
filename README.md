# EmployeeMgmt
.NET SDK: 10.0.403

## Run Instructions
```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test

# Run the console app
dotnet run --project src/EmployeeMgmt.App
```
## Startup Menu
Running the app with no arguments starts an interactive menu:

```text
=== Employee Management Menu ===
1. List employees
2. Find employee by ID
3. Add employee
4. Exit
Type 1-4 and press Enter. Type 4 to exit.
Enter choice: abc
Invalid choice. Please try again.
=== Employee Management Menu ===
1. List employees
2. Find employee by ID
3. Add employee
4. Exit
Type 1-4 and press Enter. Type 4 to exit.
Enter choice: 4
Goodbye!
```

## Demo output

Run the employee demo with `dotnet run --project src/EmployeeMgmt.App -- demo`.
The demo prints the five seeded employees. Its summary section begins with:

```text
=== EmployeeSummary Records ===
Summary: EmployeeSummary { Id = 1, Name = Alice, Role = Contractor, Salary = 144000 }
Summary: EmployeeSummary { Id = 2, Name = Bob, Role = Contractor, Salary = 76800 }
```

## Value vs Reference Types & Nullables
- **Value types:** `int`, `decimal`, `DateTime`, `struct` - stored on stack, copied by value
- **Reference types:** `string`, `class` (`Employee`, `Manager`, `Department`) - stored on heap, referenced by pointer
- **Nullable matters:** `string?` allows null to represent "no value" explicitly. With nullable reference types enabled, the compiler warns when null might cause issues, preventing NullReferenceExceptions.

## .NET Tooling (TODO 6)
- **dotnet restore** - Downloads NuGet packages (e.g., xUnit, test SDK) defined in `.csproj` files
- **dotnet build** - Compiles all projects in the solution, resolving references
- **dotnet test** - Discovers and runs xUnit tests, reports pass/fail
- **dotnet run** - Builds and executes a project
- **.csproj files** - Define target framework, dependencies, references between projects
- **NuGet** - Package manager; xUnit packages are restored automatically
- **Debugger** - Use F5 in VS Code with C# extension to debug with breakpoints

