using System.ComponentModel.DataAnnotations;

namespace BudgetPlaner.Entities
{
    public class PlanStatus
    {
        [Key]
        public byte StatusId { get; set; }
        public string Name { get; set; } = null!;


    }
}
