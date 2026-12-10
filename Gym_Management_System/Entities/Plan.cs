namespace Gym_Management_System.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; } = default!;
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;

        #region Relationships

        public ICollection<Membership> PlanSubscriptions{ get; set; } = new HashSet<Membership>();
        #endregion

    }
}
