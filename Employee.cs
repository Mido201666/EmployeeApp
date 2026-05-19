// Employee.cs
// Defines the Employee class with Id, FirstName, and LastName properties.
// Also overloads the == and != comparison operators to compare employees by Id.

namespace EmployeeApp
{
    /// <summary>
    /// Represents an employee with a unique Id, first name, and last name.
    /// </summary>
    public class Employee
    {
        // ── Properties ────────────────────────────────────────────────────────────

        /// <summary>Unique identifier for the employee.</summary>
        public int Id { get; set; }

        /// <summary>Employee's first name.</summary>
        public string FirstName { get; set; }

        /// <summary>Employee's last name.</summary>
        public string LastName { get; set; }

        // ── Operator Overloads ────────────────────────────────────────────────────

        /// <summary>
        /// Overloads the == operator to compare two Employee objects by their Id.
        /// Returns true if both employees have the same Id value.
        /// NOTE: Comparison operators must be overloaded in pairs (== and !=).
        /// </summary>
        /// <param name="emp1">The first Employee to compare.</param>
        /// <param name="emp2">The second Employee to compare.</param>
        /// <returns>True if emp1.Id equals emp2.Id; otherwise false.</returns>
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // Handle null cases to avoid NullReferenceException
            // If both are null, they are considered equal
            if (emp1 is null && emp2 is null) return true;

            // If only one is null, they cannot be equal
            if (emp1 is null || emp2 is null) return false;

            // Compare employees solely by their Id property
            return emp1.Id == emp2.Id;
        }

        /// <summary>
        /// Overloads the != operator as the logical inverse of ==.
        /// Required by C# whenever == is overloaded (operators must come in pairs).
        /// </summary>
        /// <param name="emp1">The first Employee to compare.</param>
        /// <param name="emp2">The second Employee to compare.</param>
        /// <returns>True if emp1.Id does NOT equal emp2.Id; otherwise false.</returns>
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Reuse the == operator and negate its result to stay DRY
            return !(emp1 == emp2);
        }

        // ── Overrides ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Overrides Equals() to keep it consistent with the == operator.
        /// Best practice: always override Equals when overloading ==.
        /// </summary>
        public override bool Equals(object obj)
        {
            // Cast the incoming object to Employee and reuse == logic
            return this == obj as Employee;
        }

        /// <summary>
        /// Overrides GetHashCode() because Equals() is overridden.
        /// Objects that are equal must return the same hash code.
        /// We base the hash on Id since that is our equality key.
        /// </summary>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        /// <summary>
        /// Returns a readable string representation of the employee.
        /// Useful for Console.WriteLine output.
        /// </summary>
        public override string ToString()
        {
            return $"Employee {{ Id = {Id}, Name = {FirstName} {LastName} }}";
        }
    }
}
