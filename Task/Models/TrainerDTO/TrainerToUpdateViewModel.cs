using System.ComponentModel.DataAnnotations;
using Task.Data.Entites.Enums;

namespace Task.Models.TrainerDTO
{
    public class TrainerToUpdateViewModel
    {
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required.")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Specialty is required.")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = null!;
    }
}
