using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data;

public class Category
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = "#6366f1";
}
