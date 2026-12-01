using SmartSupport.Identity.Application.Interfaces;
using SmartSupport.Identity.Application.Services;
using SmartSupport.Identity.Infrastructure.Options;
using SmartSupport.Identity.Infrastructure.Persistence;
using SmartSupport.Identity.Infrastructure.Persistence.Repositories;
using SmartSupport.Identity.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("IdentityDb")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "IdentityDb or DefaultConnection connection string is missing.");

            // All repositories and the UnitOfWork resolve the same scoped IdentityDbContext instance.
            services.AddDbContext<IdentityDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUnitOfWork, IdentityUnitOfWork>();

            services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
            services.AddScoped<IJwtOptions>(sp => sp.GetRequiredService<IOptions<JwtOptions>>().Value);

            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();

            return services;
        }
    }
}
