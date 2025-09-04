namespace BudgetPlaner.Entities
{
    public class Project
    {

        public int ProjectId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<BudgetPlan> BudgetPlans { get; set; } = new List<BudgetPlan>();

    }
}
