namespace LuxuryBagShop.Models;
using System.ComponentModel.DataAnnotations;
using LuxuryBagShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name cannot be empty")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Price cannot be empty")]
    [Range(1, 100000000, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stock cannot be empty")]
    [Range(1, 100000, ErrorMessage = "Stock must be greater than 0")]
    public int Stock { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public Category? Category { get; set; }

    public Brand? Brand { get; set; }
}
