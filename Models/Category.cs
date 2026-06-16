using System.ComponentModel.DataAnnotations;

namespace CampusBazaar.Models;

public class Category
{
    public int Id { get; set; }

    [Required] [MaxLength(50)] public string Name { get; set; } = string.Empty;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}