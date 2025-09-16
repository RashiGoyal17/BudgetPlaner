using BudgetPlaner.Entities;

namespace BudgetPlaner.Data
{
    public class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (!db.Months.Any())
            {
                db.Months.AddRange(Enumerable.Range(1, 12)
                    .Select(i => new MonthLkp { MonthId = (byte)i, Name = new DateTime(2000, i, 1).ToString("MMM") }));
            }

            if (!db.PlanStatuses.Any())
            {
                db.PlanStatuses.AddRange(
                    new PlanStatus { StatusId = 1, Name = "Planned" },
                    new PlanStatus { StatusId = 2, Name = "Approved" },
                    new PlanStatus { StatusId = 3, Name = "OverBudget" }
                );
            }

            if (!db.Projects.Any())
            {
                db.Projects.Add(new Project { Name = "Apollo", Code = "PRJ001" });
            }

            if (!db.Employees.Any())
            {
                db.Employees.Add(new Employee { FirstName = "John", LastName = "Doe", EmployeeCode = "EMP001" });
            }

            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User { Username = "admin", PasswordHash = "admin123", Role = "Admin" },  // Plaintext for demo; hash in prod
                    new User { Username = "user", PasswordHash = "user123", Role = "User" }
                );
            }

            db.SaveChanges();
        }

    }
}
