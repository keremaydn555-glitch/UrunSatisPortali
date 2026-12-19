namespace UrunSatisPortali.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string AppUserId { get; set; } = string.Empty;
        public AppUser? AppUser { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
