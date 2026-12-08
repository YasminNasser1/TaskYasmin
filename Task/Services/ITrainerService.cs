using Task.Models.TrainerDTO;

namespace Task.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        TrainerDetailsViewModel? GetTrainerDetails(int id);
        TrainerToUpdateViewModel? GetTrainerForUpdate(int id);
        bool CreateTrainer(CreateTrainerViewModel model, out string? errorMessage);
        bool UpdateTrainer(int id, TrainerToUpdateViewModel model, out string? errorMessage);
        bool DeleteTrainer(int id, out string? errorMessage);
    }
}
