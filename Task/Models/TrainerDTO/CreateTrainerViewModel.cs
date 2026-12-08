using System.ComponentModel.DataAnnotations;
using Task.Data.Entites.Enums;

namespace Task.Models.TrainerDTO
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must 2 and 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter valid email address.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone required.")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date of bir required.")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Specialty is required.")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = null!;
    }
}
