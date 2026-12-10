using Gym_Management_System.Entities.Enums;

namespace Gym_Management_System.Entities
{
    public class Trainer : GymUser
    {
        public DateTime Hiredate { get; set; } = default!;
        public Specialities Speciality { get; set; } = default!;

        #region Relationships
        public ICollection<Session> TrainerSession { get; set; } = new HashSet<Session>();

        #endregion

    }
}

