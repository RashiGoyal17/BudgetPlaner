namespace BudgetPlaner.Entities
{
    public class BudgetPlan
    {

        public long BudgetPlanId { get; set; }
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public short Year { get; set; }
        public byte MonthId { get; set; }
        public decimal BudgetAllocated { get; set; }
        public decimal HoursPlanned { get; set; }
        public byte StatusId { get; set; }
        public string? Comments { get; set; }
        public byte[] RowVersion { get; set; } = default!;

        public Project Project { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
        public PlanStatus Status { get; set; } = null!;
        public MonthLkp Month { get; set; } = null!;



    }
}
