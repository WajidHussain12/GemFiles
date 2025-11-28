using VOMS.Domain.Entities.lcs_voms.SecurityUserManagementEntities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace VOMS.Persistence.Configurations
{
    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.Property(r => r.Description)
                .HasMaxLength(500);
            builder.Property(r => r.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
            builder.Property(r => r.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            // Seed default roles
            builder.HasData(
               new ApplicationRole
                {
                    Id = 1,
                    Name = "HubOperationsUser",
                    NormalizedName = "Hub Operations User",
                    Description = "Hub level Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }, new ApplicationRole
                {
                    Id = 2,
                    Name = "LineHaulControlRoom",
                    NormalizedName = "Line Haul Control Room",
                    Description = "Network Wide Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }, new ApplicationRole
                {
                    Id = 3,
                    Name = "ZonalHead",
                    NormalizedName = "Zonal Head",
                    Description = "Zone Level Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },new ApplicationRole
                {
                    Id = 4,
                    Name = "RegionalManager",
                    NormalizedName = "Regional Manager",
                    Description = "Regional Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new ApplicationRole
                {
                    Id = 5,
                    Name = "HeadOfficeOperation",
                    NormalizedName = "Head Office Operation",
                    Description = "Full system Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new ApplicationRole
                {
                    Id = 6,
                    Name = "SystemAdministrator",
                    NormalizedName = "SUPER ADMIN",
                    Description = "Super Administrator with Full Access",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );
        }
    }
}