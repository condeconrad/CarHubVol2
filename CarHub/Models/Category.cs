using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
  
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa kategorii jest wymagana")]
        [Display(Name = "Nazwa kategorii")]
        [StringLength(50, ErrorMessage = "Nazwa nie może być dłuższa niż 50 znaków")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Opis")]
        [StringLength(200, ErrorMessage = "Opis nie może być dłuższy niż 200 znaków")]
        public string? Description { get; set; }

        
        public ICollection<VehicleListing> Listings { get; set; } = new List<VehicleListing>();
    }
}
