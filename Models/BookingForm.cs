using System.ComponentModel.DataAnnotations;

namespace bienbadong.Models
{
    public class BookingForm
    {
        [Required] public string FullName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Phone] public string Phone { get; set; } = "";
        [Required] public string TourName { get; set; } = "";
        [Required] public DateTime TravelDate { get; set; }
        [Range(1, 50)] public int Guests { get; set; } = 1;
        public string? Note { get; set; }
    }

}
