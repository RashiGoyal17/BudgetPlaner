namespace BudgetPlaner.DTOs
{
    public record BudgetPlanDto(
        long BudgetPlanId,
        string ProjectCode,
        string EmployeeCode,
        short Year,              
        byte MonthId,
        decimal BudgetAllocated,
        decimal HoursPlanned,
        decimal Cost,
        string Status,
        string? Comments
    );
}
