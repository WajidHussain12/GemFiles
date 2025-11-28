using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VOMS.Application.Interfaces.Context;
using VOMS.Domain.Entities.lcs_voms.SecurityUserManagementEntities;
using VOMS.Persistence.Context;

namespace VOMS.Persistence
{
    public static class PersistenceServiceExtensions
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ILcsBillingDownloadDbContext, LcsBillingDownloadDbContext>();
            services.AddScoped<IOmsLeopardsOnlineDbContext, OmsLeopardsOnlineDbContext>();
            services.AddScoped<ICodPaymentReceiveDbContext, CodPaymentReceiveDbContext>();
            services.AddScoped<ILcsOperationDbContext, LcsOperationDbContext>();
            services.AddScoped<ILcsEshipmentDbContext, LcsEshipmentDbContext>();
            services.AddScoped<IOmsLeopardsDbContext, OmsLeopardsDbContext>();
            services.AddScoped<ILcsBillingDbContext, LcsBillingDbContext>();
            services.AddScoped<ILcsOnlineDbContext, LcsOnlineDbContext>();
            services.AddScoped<ILcsSetupDbContext, LcsSetupDbContext>();
            services.AddScoped<ILcsUsersDbContext, LcsUsersDbContext>();
            services.AddScoped<ILcsVomsDbContext, LcsVomsDbContext>();
            services.AddScoped<ILcsRefDbContext, LcsRefDbContext>();
            services.AddScoped<ILcsDbDbContext, LcsDbDbContext>();
            services.AddScoped<ILcsHrDbContext, LcsHrDbContext>();
            services.AddScoped<ILcsDbContext, LcsDbContext>();
            services.AddScoped<IMrmDbContext, MrmDbContext>();


            // Get connection strings from configuration

            var VOMSConnectionString = configuration.GetConnectionString("lcs_vomsConnectionString");

            // Define server version once (MySQL 8.0 is common, adjust as needed)
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 21));


            // ====================================================
            // 1. Register VOMS Database (LcsVomsDbContext)
            // ====================================================

            services.AddDbContext<LcsVomsDbContext>(options =>
                options.UseMySql(
                    VOMSConnectionString,
                    serverVersion
                ));

            // ====================================================
            // 2. COD Payment Receive
            // ====================================================
            var codPaymentReceiveConnectionString = configuration.GetConnectionString("cod_payment_receiveConnectionString");
            services.AddDbContext<CodPaymentReceiveDbContext>(options =>
                options.UseMySql(codPaymentReceiveConnectionString, serverVersion));

            // ====================================================
            // 3. LCS Main
            // ====================================================
            var lcsConnectionString = configuration.GetConnectionString("lcsConnectionString");
            services.AddDbContext<LcsDbContext>(options =>
                options.UseMySql(lcsConnectionString, serverVersion));

            // ====================================================
            // 4. LCS Billing
            // ====================================================
            var lcsBillingConnectionString = configuration.GetConnectionString("lcs_billingConnectionString");
            services.AddDbContext<LcsBillingDbContext>(options =>
                options.UseMySql(lcsBillingConnectionString, serverVersion));

            // ====================================================
            // 5. LCS Billing Download
            // ====================================================
            var lcsBillingDownloadConnectionString = configuration.GetConnectionString("lcs_billing_downloadConnectionString");
            services.AddDbContext<LcsBillingDownloadDbContext>(options =>
                options.UseMySql(lcsBillingDownloadConnectionString, serverVersion));

            // ====================================================
            // 6. LCS DB
            // ====================================================
            var lcsDbConnectionString = configuration.GetConnectionString("lcs_dbConnectionString");
            services.AddDbContext<LcsDbDbContext>(options =>
                options.UseMySql(lcsDbConnectionString, serverVersion));

            // ====================================================
            // 7. LCS eShipment
            // ====================================================
            var lcsEshipmentConnectionString = configuration.GetConnectionString("lcs_eshipmentConnectionString");
            services.AddDbContext<LcsEshipmentDbContext>(options =>
                options.UseMySql(lcsEshipmentConnectionString, serverVersion));

            // ====================================================
            // 8. LCS HR
            // ====================================================
            var lcsHrConnectionString = configuration.GetConnectionString("lcs_hrConnectionString");
            services.AddDbContext<LcsHrDbContext>(options =>
                options.UseMySql(lcsHrConnectionString, serverVersion));

            // ====================================================
            // 9. LCS Online
            // ====================================================
            var lcsOnlineConnectionString = configuration.GetConnectionString("lcs_onlineConnectionString");
            services.AddDbContext<LcsOnlineDbContext>(options =>
                options.UseMySql(lcsOnlineConnectionString, serverVersion));

            // ====================================================
            // 10. LCS Operation
            // ====================================================
            var lcsOperationConnectionString = configuration.GetConnectionString("lcs_operationConnectionString");
            services.AddDbContext<LcsOperationDbContext>(options =>
                options.UseMySql(lcsOperationConnectionString, serverVersion));

            // ====================================================
            // 11. LCS Ref
            // ====================================================
            var lcsRefConnectionString = configuration.GetConnectionString("lcs_refConnectionString");
            services.AddDbContext<LcsRefDbContext>(options =>
                options.UseMySql(lcsRefConnectionString, serverVersion));

            // ====================================================
            // 12. LCS Setup
            // ====================================================
            var lcsSetupConnectionString = configuration.GetConnectionString("lcs_setupConnectionString");
            services.AddDbContext<LcsSetupDbContext>(options =>
                options.UseMySql(lcsSetupConnectionString, serverVersion));

            // ====================================================
            // 13. LCS Users
            // ====================================================
            var lcsUsersConnectionString = configuration.GetConnectionString("lcs_usersConnectionString");
            services.AddDbContext<LcsUsersDbContext>(options =>
                options.UseMySql(lcsUsersConnectionString, serverVersion));

            // ====================================================
            // 14. MRM
            // ====================================================
            var mrmConnectionString = configuration.GetConnectionString("mrmConnectionString");
            services.AddDbContext<MrmDbContext>(options =>
                options.UseMySql(mrmConnectionString, serverVersion));

            // ====================================================
            // 15. OMS Leopards
            // ====================================================
            var omsLeopardsConnectionString = configuration.GetConnectionString("oms_leopardsConnectionString");
            services.AddDbContext<OmsLeopardsDbContext>(options =>
                options.UseMySql(omsLeopardsConnectionString, serverVersion));

            // ====================================================
            // 16. OMS Leopards Online
            // ====================================================
            var omsLeopardsOnlineConnectionString = configuration.GetConnectionString("oms_leopards_onlineConnectionString");
            services.AddDbContext<OmsLeopardsOnlineDbContext>(options =>
                options.UseMySql(omsLeopardsOnlineConnectionString, serverVersion));

            // ====================================================
            // Identity Registration in DI Container
            // ====================================================

            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<LcsVomsDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager<SignInManager<ApplicationUser>>();
        }
    }
}