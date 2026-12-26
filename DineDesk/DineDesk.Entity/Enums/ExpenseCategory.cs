using System.ComponentModel.DataAnnotations;

namespace DineDesk.Entity.Enums;

public enum ExpenseCategory
{
    [Display(Name = "Mutfak & Gıda")]
    Kitchen = 1,

    [Display(Name = "İçecek & Tedarik")]
    Beverage = 2,

    [Display(Name = "Fatura (Elektrik, Su, Doğalgaz, İnternet)")]
    UtilityBills = 3,

    [Display(Name = "Personel & Maaş")]
    Staff = 4,

    [Display(Name = "Kira & Aidat")]
    Rent = 5,

    [Display(Name = "Temizlik & Sarf Malzeme")]
    CleaningAndSupplies = 6,

    [Display(Name = "Bakım & Onarım")]
    Maintenance = 7,

    [Display(Name = "Vergi & Resmi Ödemeler")]
    Taxes = 8,

    [Display(Name = "Diğer Giderler")]
    Other = 9
}
