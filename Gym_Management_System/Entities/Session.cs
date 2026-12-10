using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_Management_System.Entities
{
    public class Session : BaseEntity
    {
        public int Capacity { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
       
        #region Relationships

        public int TrainerId { get; set; } = default!;

        [InverseProperty(nameof(Trainer.TrainerSession))]
        public Trainer Trainer { get; set; } = default!;

        #endregion
    }
}
