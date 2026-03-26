namespace LuxuryBagShop.Models
{
    public class SiteBanner
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? ImageUrl { get; set; }

        public string? MobileImageUrl { get; set; }

        public string? Link { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; }

        public DateTime? SaleEnd { get; set; }
    }
}