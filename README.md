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

### Sample output
**Sample run output highlights:**
=== Polymorphism Demo (Describe()) ===
Contractor 1: Alice, Agency: TechStaff, ContractMonths: 12
Contractor 2: Bob, Agency: DevPro, ContractMonths: 6
Manager 3: Carol, TeamSize: 2, TotalComp: $135,000.00
Contractor 4: David, Agency: TechStaff, ContractMonths: 12
Contractor 5: Eve, Agency: DevPro, ContractMonths: 9

=== EmployeeSummary Records ===
Summary: EmployeeSummary { Id = 1, Name = Alice, Role = Contractor, Salary = 144000 }
Summary: EmployeeSummary { Id = 2, Name = Bob, Role = Contractor, Salary = 76800 }
Summary: EmployeeSummary { Id = 3, Name = Carol, Role = Manager, Salary = 120000 }
Summary: EmployeeSummary { Id = 4, Name = David, Role = Contractor, Salary = 124800 }
Summary: EmployeeSummary { Id = 5, Name = Eve, Role = Contractor, Salary = 100800 }

=== Manager Details ===
Manager Carol has 2 team members, Bonus: $15,000.00

=== Department Demo ===
Department 1: Engineering, EmployeeCount: 3

=== Exception Handling ===
[Duplicate] Caught: Employee with Id 1 already exists.
[Empty Name] Caught: Name cannot be empty (Parameter 'name')

Total employees in repo: 5

=== Async + Cancellation Demo ===
Operation was cancelled due to timeout.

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

