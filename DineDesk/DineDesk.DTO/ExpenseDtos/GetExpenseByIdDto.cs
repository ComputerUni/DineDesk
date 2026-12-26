using DineDesk.DTO.Common;
using DineDesk.Entity.Enums;

namespace DineDesk.DTO.ExpenseDtos;

public class GetExpenseByIdDto : BaseDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
}
