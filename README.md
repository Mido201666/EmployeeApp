# EmployeeApp — C# Operator Overloading Demo

A small console application that demonstrates **operator overloading** in C#.

## What it does

| Feature | Details |
|---|---|
| `Employee` class | `Id` (int), `FirstName` (string), `LastName` (string) |
| `==` overload | Compares two employees **by Id only** |
| `!=` overload | Required pair for `==`; returns the inverse |
| `Equals` / `GetHashCode` | Kept consistent with `==` (best practice) |
| Null safety | Both operators handle `null` without throwing |

## Expected console output

```
=== Employee Comparison Demo ===

emp1 → Employee { Id = 1, Name = Ahmed Al-Ghamdi }
emp2 → Employee { Id = 2, Name = Mohammed Al-Otaibi }

emp1 == emp2  → False
emp1 != emp2  → True

emp1 → Employee { Id = 1, Name = Ahmed Al-Ghamdi }
emp3 → Employee { Id = 1, Name = Sara Al-Zahrani }  (same Id as emp1)

emp1 == emp3  → True
emp1 != emp3  → False

emp1 == null  → False
emp1 != null  → True

=== Demo complete ===
```

## How to run

```bash
git clone <your-repo-url>
cd EmployeeApp
dotnet run
```

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download).
