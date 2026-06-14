using System.ComponentModel.DataAnnotations;

namespace bienbadong.Models
{
    public class Tour
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public int Duration { get; set; }

        [StringLength(50)]
        public string Category { get; set; } = "";

        public string ImageUrl { get; set; } = "";

        public ICollection<Booking>? Bookings { get; set; }
    }
}