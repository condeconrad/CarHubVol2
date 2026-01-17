using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Treść komentarza jest wymagana")]
        [Display(Name = "Treść")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Komentarz musi mieć od 3 do 500 znaków")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Data dodania")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        
        [Required]
        public int ListingId { get; set; }
        public VehicleListing? Listing { get; set; }

        
        [Required]
        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser? Author { get; set; }
    }
}
