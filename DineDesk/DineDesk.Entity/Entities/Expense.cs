using DineDesk.Entity.Common;
using DineDesk.Entity.Enums;

namespace DineDesk.Entity.Entities;

public class Expense : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
}
