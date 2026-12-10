using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {

            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.Property(x => x.Phone).IsUnicode();
            builder.Property(x => x.Email).IsUnicode();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("ck_Email", "[Email] like ' _%@_%._%'");
                t.HasCheckConstraint("ck_Phone", "[Phone] like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");

            });
        }
    }
}
