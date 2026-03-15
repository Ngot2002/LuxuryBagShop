using System.ComponentModel.DataAnnotations;

namespace LuxuryBagShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal Total { get; set; }
        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }


        public List<OrderDetail> OrderDetails { get; set; }
    }
}