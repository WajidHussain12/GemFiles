using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VOMS.Domain.Entities.LCS_VOMS;
namespace VOMS.Persistence.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.HasKey(v => v.VehicleId);
            builder.Property(v => v.RegistrationNumber)
                .IsRequired()
                .HasMaxLength(50);
            // Enum stored as string in database (recommended)
            builder.Property(v => v.Status)
                .HasConversion<string>()
                .HasMaxLength(50);
            // Or store as integer:
            // builder.Property(v => v.Status)
            //     .HasConversion<int>();
            builder.HasOne(v => v.CurrentLocation)
                .WithMany()
                .HasForeignKey(v => v.CurrentLocationId)
                .OnDelete(DeleteBehavior.Restrict);
            // Index on status for faster queries
            builder.HasIndex(v => v.Status);
            builder.HasIndex(v => v.IsActive);
        }
    }
}
