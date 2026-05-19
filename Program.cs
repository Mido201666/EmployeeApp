// Program.cs
// Entry point for the EmployeeApp console application.
// Instantiates Employee objects, then demonstrates the overloaded == and != operators.

using System;

namespace EmployeeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Employee Comparison Demo ===\n");

            // ── Test 1: Two different employees (different Id values) ─────────────

            // Create the first employee and assign property values
            Employee emp1 = new Employee
            {
                Id        = 1,           // Unique identifier
                FirstName = "Ahmed",     // First name
                LastName  = "Al-Ghamdi"  // Last name
            };

            // Create the second employee with a different Id
            Employee emp2 = new Employee
            {
                Id        = 2,
                FirstName = "Mohammed",
                LastName  = "Al-Otaibi"
            };

            // Display the two employee objects using their overridden ToString()
            Console.WriteLine($"emp1 → {emp1}");
            Console.WriteLine($"emp2 → {emp2}\n");

            // Use the overloaded == operator to check if emp1 and emp2 are equal
            // Expected: false, because their Ids are different (1 vs 2)
            Console.WriteLine($"emp1 == emp2  → {emp1 == emp2}");   // false

            // Use the overloaded != operator (required pair of ==)
            // Expected: true, because the Ids are NOT the same
            Console.WriteLine($"emp1 != emp2  → {emp1 != emp2}\n"); // true

            // ── Test 2: Two employees sharing the same Id ─────────────────────────

            // Create a third employee whose Id matches emp1
            Employee emp3 = new Employee
            {
                Id        = 1,          // Same Id as emp1 → should be "equal"
                FirstName = "Sara",     // Different name — only Id is compared
                LastName  = "Al-Zahrani"
            };

            Console.WriteLine($"emp1 → {emp1}");
            Console.WriteLine($"emp3 → {emp3}  (same Id as emp1)\n");

            // Expected: true, because both have Id = 1
            Console.WriteLine($"emp1 == emp3  → {emp1 == emp3}");   // true

            // Expected: false, because they ARE equal by Id
            Console.WriteLine($"emp1 != emp3  → {emp1 != emp3}\n"); // false

            // ── Test 3: Null safety check ─────────────────────────────────────────

            // Assign null to emp2 to verify the null-guard inside the operator
            emp2 = null;

            // Expected: false (emp1 is a valid object, emp2 is null)
            Console.WriteLine($"emp1 == null  → {emp1 == emp2}");   // false

            // Expected: true
            Console.WriteLine($"emp1 != null  → {emp1 != emp2}");   // true

            Console.WriteLine("\n=== Demo complete ===");
        }
    }
}
