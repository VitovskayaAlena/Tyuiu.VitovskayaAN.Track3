using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data;

public class FinancialTransaction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название операции")]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, 100000000, ErrorMessage = "Сумма должна быть больше нуля")]
    public decimal Amount { get; set; }

    [Required]
    public string Type { get; set; } = "Расход";

    [Required]
    public string Category { get; set; } = "Другое";

    public DateTime Date { get; set; } = DateTime.Today;
}
