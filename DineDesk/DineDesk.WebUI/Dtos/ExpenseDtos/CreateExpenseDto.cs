using DineDesk.Entity.Enums;

namespace DineDesk.WebUI.Dtos.ExpenseDtos
{
    public class CreateExpenseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public ExpenseCategory? Category { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? ExpenseDate { get; set; }
    }
}
