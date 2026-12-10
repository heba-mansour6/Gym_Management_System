using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
             .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t => {
                t.HasCheckConstraint("CK_Capacity", "[Capacity] between 1 and 25");
                t.HasCheckConstraint("CK_EndAndStart", "[EndDate] > [StartDate]");
            });
        }
    }
}
