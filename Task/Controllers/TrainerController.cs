using Microsoft.AspNetCore.Mvc;
using Task.Models.TrainerDTO;
using Task.Services;

namespace Task.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var trainers = _trainerService.GetAllTrainers();
            return View(trainers);
        }


        [HttpGet]
        public IActionResult Detaies(int id)
        {
            if (id <= 0) return BadRequest();
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer is null) return NotFound();
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!_trainerService.CreateTrainer(model, out var errorMessage))
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Failed to create trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0) return BadRequest();

            var model = _trainerService.GetTrainerForUpdate(id);
            if (model is null) return NotFound();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id, TrainerToUpdateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!_trainerService.UpdateTrainer(id, model, out var errorMessage))
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Failed to update trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0) return BadRequest();

            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer is null) return NotFound();

            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_trainerService.DeleteTrainer(id, out var errorMessage))
            {
                TempData["ErrorMessage"] = errorMessage ?? "Failed to delete";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer delete.";
            return RedirectToAction(nameof(Index));
        }
    }
}
