namespace BudgetPlaner.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<BudgetPlan> BudgetPlans { get; set; } = new List<BudgetPlan>();

    }
}
