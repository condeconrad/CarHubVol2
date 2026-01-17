using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{

    public class Favorite
    {
        public int Id { get; set; }

        [Display(Name = "Data dodania")]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        
        [Required]
        public int ListingId { get; set; }
        public VehicleListing? Listing { get; set; }
    }
}
