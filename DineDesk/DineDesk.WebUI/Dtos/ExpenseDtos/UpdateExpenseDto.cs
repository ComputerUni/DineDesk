using DineDesk.Entity.Enums;
using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.ExpenseDtos
{
    public class UpdateExpenseDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public ExpenseCategory? Category { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? ExpenseDate { get; set; }
    }
}
