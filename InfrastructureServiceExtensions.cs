using Microsoft.Extensions.DependencyInjection;
using VOMS.Application.Interfaces.Identity;
using VOMS.Infrastructure.Services.Identity;
namespace VOMS.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            // Register custom services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITokenService, TokenService>();
        }
    }
}