namespace Gym_Management_System.Entities
{
    public class Member:GymUser
    {
        public string? photo { get; set; } = default!;


        #region Relationships

        public ICollection<Membership> MemberSubscriptions { get; set; } = new HashSet<Membership>();

        #endregion

    }
}
