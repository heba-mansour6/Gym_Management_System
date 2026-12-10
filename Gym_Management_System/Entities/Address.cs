using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Entities
{
    [Owned]
    public class Address
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public int BuildingNumber { get; set; } = default!;
    }
}
