using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserService.UserService.Application.Interfaces;
using UserService.UserService.Application.Services;
using UserService.UserService.Infrastructure.Data;

namespace UserService.UserService.Infrastructure.Configuration;

public static class ServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, IConfiguration configuration)
    {
        //Configura el DBContext con PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

        //Registrar servicio de User
        services.AddScoped<IUserrepository, UserRepository>();

        //Registrar servicio de JWT
        services.AddScoped<IJwtService, JwtService>();

        //Configurar autenticacion JWT para la API
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"] ?? throw new Exception("JWT Key no configurada")));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.Zero
            };
        });


        return services;
    }
}
