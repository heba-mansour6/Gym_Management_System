namespace Gym_Management_System.Entities
{
    public class Session:BaseEntity
    {
        public int Capacity { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
    }
}
