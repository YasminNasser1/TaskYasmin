using Task.Data.Entites.Enums;

namespace Task.Data.Entites
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Specialties Specialties { get; set; }
        public Address Address { get; set; } = new Address();
        public DateTime CreatedAt { get; set; } // Hire Date
        public DateTime? UpdatedAt { get; set; }
    }
}
