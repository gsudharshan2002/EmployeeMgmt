using EmployeeMgmt.Core;
using System.Linq;

namespace EmployeeMgmt.App;

public class Program
{
    public static async Task Main(string[] args)
    {
        var inMemoryRepo = new InMemoryEmployeeRepository();
        IEmployeeRepository repo = inMemoryRepo;
        
        // Seed with different employee types (polymorphism)
        var emp1 = new Contractor(1, "Alice", 75m, "TechStaff", 12);
        var emp2 = new Contractor(2, "Bob", 80m, "DevPro", 6);
        var manager = new Manager(3, "Carol", 120000m, 15000m);
        var emp3 = new Contractor(4, "David", 65m, "TechStaff", 12);
        var emp4 = new Contractor(5, "Eve", 70m, "DevPro", 9);
        
        manager.AddToTeam(emp1);
        manager.AddToTeam(emp2);
        
        repo.Add(emp1);
        repo.Add(emp2);
        repo.Add(manager);
        repo.Add(emp3);
        repo.Add(emp4);

        if (args.Length == 0)
        {
            while (true)
            {
                ShowMenu();
                Console.Write("Enter choice: ");
                var choice = Console.ReadLine();
                if (choice == null)
                {
                    return;
                }
                if (choice == "1")
                {
                    Console.WriteLine("List employees - coming soon");
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Find employee by ID - coming soon");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Add employee - coming soon");
                }
                else if (choice == "4")
                {
                    Console.WriteLine("Goodbye!");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }

            }
        }
        
        // Demonstrate polymorphism
        Console.WriteLine("=== Polymorphism Demo (Describe()) ===");
        foreach (var e in repo.GetAll())
        {
            Console.WriteLine(e.Describe());
        }
        
        // Use record DTO
        Console.WriteLine("\n=== EmployeeSummary Records ===");
        var summaries = repo.GetAll()
            .Select(e => new EmployeeSummary(
                e.Id, 
                e.Name, 
                e.GetType().Name, 
                e.Salary))
            .ToList();
        
        foreach (var s in summaries)
        {
            Console.WriteLine($"Summary: {s}");
        }
        
        // Demonstrate encapsulation - Manager's Bonus is private set
        Console.WriteLine($"\n=== Manager Details ===");
        Console.WriteLine($"Manager {manager.Name} has {manager.Team.Count} team members, Bonus: {manager.Bonus:C}");
        
        // Demonstrate Department
        Console.WriteLine("\n=== Department Demo ===");
        var engDept = new Department(1, "Engineering");
        engDept.AddEmployee(emp1);
        engDept.AddEmployee(emp2);
        engDept.AddEmployee(manager);
        Console.WriteLine(engDept.Describe());
        
        // Exception handling
        Console.WriteLine("\n=== Exception Handling ===");
        try
        {
            repo.Add(new Contractor(1, "Duplicate", 75m, "X", 12));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Duplicate] Caught: {ex.Message}");
        }
        
        try
        {
            var newMgr = new Manager(6, "", 50000m, 5000m);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Empty Name] Caught: {ex.Message}");
        }
        
        Console.WriteLine($"\nTotal employees in repo: {repo.Count}");

        Console.WriteLine("\n=== Async + Cancellation Demo ===");
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
            var loaded = await inMemoryRepo.LoadEmployeesAsync(cts.Token);
            Console.WriteLine($"Loaded {loaded.Count} employees asynchronously.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was cancelled due to timeout.");
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== Employee Management Menu ===");
        Console.WriteLine("1. List employees");
        Console.WriteLine("2. Find employee by ID");
        Console.WriteLine("3. Add employee");
        Console.WriteLine("4. Exit");
        Console.WriteLine("Type 1-4 and press Enter. Type 4 to exit.");
    }
}
