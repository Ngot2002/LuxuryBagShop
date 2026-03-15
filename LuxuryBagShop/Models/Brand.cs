using System.ComponentModel.DataAnnotations;

namespace LuxuryBagShop.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}

