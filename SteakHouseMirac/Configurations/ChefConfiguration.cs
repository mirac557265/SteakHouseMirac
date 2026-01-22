using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SteakHouseMirac.Models;

namespace SteakHouseMirac.Configurations
{
    public class ChefConfiguration : IEntityTypeConfiguration<Chef>
    {
        public void Configure(EntityTypeBuilder<Chef> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(64);
            builder.Property(c => c.ImagePath).IsRequired();
            builder
                .HasOne(c => c.Position)
                .WithMany(p => p.Chefs)
                .HasForeignKey(c => c.PositionId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
