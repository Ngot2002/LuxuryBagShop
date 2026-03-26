namespace LuxuryBagShop.Models;
using System.ComponentModel.DataAnnotations;
using LuxuryBagShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Giá không được để trống")]
    [Range(1, 100000000, ErrorMessage = "Giá phải lớn hơn 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Giá không được để trống")]
    [Range(1, 99999999999, ErrorMessage = "số lượng không được nhỏ hơn 0")]
    public int Stock { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public string? ImageUrl2 { get; set; }
    public string? ImageUrl3 { get; set; }
    public string? ImageUrl4 { get; set; }
    public string? ImageUrl5 { get; set; }
    public string? ImageUrl6 { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public Category? Category { get; set; }

    public Brand? Brand { get; set; }

    public bool IsHot { get; set; }

    public int HotOrder { get; set; }
}
