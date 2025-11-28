using VOMS.Domain.Entities.lcs_voms.SecurityUserManagementEntities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace VOMS.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
            builder.Property(u => u.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.HasIndex(u => u.Email)
                .IsUnique();
            builder.HasIndex(u => u.EmployeeId);
            // Navigation: User has many UserLocations
            builder.HasMany(u => u.UserLocations)
                .WithOne(ul => ul.User)
                .HasForeignKey(ul => ul.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            // Navigation: User has many ActivityLogs
            builder.HasMany(u => u.ActivityLogs)
                .WithOne(al => al.User)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}