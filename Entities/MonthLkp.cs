using System.ComponentModel.DataAnnotations;

namespace BudgetPlaner.Entities
{
    public class MonthLkp
    {
        [Key]
        public byte MonthId { get; set; }
        public string Name { get; set; } = null!;
    }
}
