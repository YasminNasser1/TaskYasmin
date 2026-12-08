using System.ComponentModel.DataAnnotations;

namespace Task.Data.Entites.Enums
{
    public enum Specialties
    {
       
        [Display(Name = "Strength Training")]
        StrengthTraining = 1,
        Yoga = 2,
        Pilates = 3,
        CrossFit = 4,
        Boxing = 5,
        Cardio = 6
    }
}
