using System.ComponentModel.DataAnnotations;
using LuxuryBagShop.Models;
using Microsoft.AspNetCore.Identity;
namespace LuxuryBagShop.Models;

public class Order
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên không được để trống")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "Sđt không được để trống")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Trường này chỉ nhập số")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Địa chỉ không được để trống")]
    public string Address { get; set; } = "";

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public string? UserId { get; set; }
    public IdentityUser? User { get; set; }
    public List<OrderDetail> OrderDetails { get; set; } = new();
}