using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace PG.ProjectName.Configurations
{
    public static class AuthConfiguration
    {
        // Configures JWT Bearer authentication based on "Auth:Provider" in appsettings.
        // Set to "Local" for self-issued tokens or "Clerk" for Clerk-based authentication.
        public static IServiceCollection AddAuthConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var authConfig = configuration.GetSection("Auth");
            var provider = authConfig["Provider"];

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    if (provider == "Clerk")
                    {
                        options.Authority = authConfig["Clerk:Authority"];
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateAudience = false
                        };
                    }
                    else
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidIssuer = authConfig["Local:Issuer"],
                            ValidAudience = authConfig["Local:Audience"],
                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(authConfig["Local:SecretKey"]!))
                        };
                    }
                });

            return services;
        }
    }
}
