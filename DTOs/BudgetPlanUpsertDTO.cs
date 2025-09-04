namespace BudgetPlaner.DTOs
{
    public record BudgetPlanUpsertDTO
    (
        string ProjectCode,
        string EmployeeCode,
        short Year,        
        byte MonthId,
        decimal BudgetAllocated,
        decimal HoursPlanned,
        string StatusName,
        string? Comments
    );
}
