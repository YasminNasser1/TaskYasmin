using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Task.Data.Entites;
using Task.Data.Entites.Enums;
using Task.Models.TrainerDTO;
using Task.Repositories;

namespace Task.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (!trainers.Any()) return [];

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialties = GetSpecialtyDisplayName(t.Specialties),
                Address = $"{t.Address.BuildingNumber} {t.Address.Street}, {t.Address.City}"
            });
        }

        public TrainerDetailsViewModel? GetTrainerDetails(int id)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(id);
            if (trainer is null) return null;

            return new TrainerDetailsViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString("dd MMM yyyy"),
                Address = $"{trainer.Address.BuildingNumber} {trainer.Address.Street}, {trainer.Address.City}",
                Specialties = GetSpecialtyDisplayName(trainer.Specialties),
                HireDate = trainer.CreatedAt.ToString("d MMM yyyy")
            };
        }

        public TrainerToUpdateViewModel? GetTrainerForUpdate(int id)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(id);
            if (trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public bool CreateTrainer(CreateTrainerViewModel model, out string? errorMessage)
        {
            errorMessage = null;
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - model.DateOfBirth.Year;
            if (model.DateOfBirth > today.AddYears(-age)) age--;
            if (age < 16)
            {
                errorMessage = "trainer must be at least 16 ";
                return false;
            }

            var trainerRepo = _unitOfWork.GetRepository<Trainer>();

            if (trainerRepo.GetAll(t => t.Email == model.Email).Any())
            {
                errorMessage = "Email is already ";
                return false;
            }

            if (trainerRepo.GetAll(t => t.Phone == model.Phone).Any())
            {
                errorMessage = "Phone is already exsit.";
                return false;
            }

            var trainer = new Trainer
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialties = model.Specialties,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                },
                CreatedAt = DateTime.Now
            };

            trainerRepo.Add(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        public bool UpdateTrainer(int id, TrainerToUpdateViewModel model, out string? errorMessage)
        {
            errorMessage = null;
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();

            var trainer = trainerRepo.GetById(id);
            if (trainer is null)
            {
                errorMessage = "Trainer no t exist";
                return false;
            }

            if (trainerRepo.GetAll(t => t.Email == model.Email && t.Id != id).Any())
            {
                errorMessage = "Email is already exist.";
                return false;
            }

            if (trainerRepo.GetAll(t => t.Phone == model.Phone && t.Id != id).Any())
            {
                errorMessage = "Phone is already in exist.";
                return false;
            }

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialties = model.Specialties;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.UpdatedAt = DateTime.Now;

            trainerRepo.Update(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        public bool DeleteTrainer(int id, out string? errorMessage)
        {
            errorMessage = null;
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();

            var trainer = trainerRepo.GetById(id);
            if (trainer is null)
            {
                errorMessage = "Trainer not found.";
                return false;
            }

            trainerRepo.Delete(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        private static string GetSpecialtyDisplayName(Specialties specialty)
        {
            var member = typeof(Specialties).GetMember(specialty.ToString()).FirstOrDefault();
            var displayAttr = member?.GetCustomAttribute<DisplayAttribute>();
            return displayAttr?.Name ?? specialty.ToString();
        }
    }
}
