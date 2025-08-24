using Azure;
using FacilityLeasing.Data.Context;
using FacilityLeasing.Data.Mappings;
using FacilityLeasing.Handlers;
using FacilityLeasing.Repositories;
using FacilityLeasing.Repositories.Interfaces;
using FacilityLeasing.Services;
using FacilityLeasing.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace FacilityLeasing;

public static class DependencyInjectionExtensions
{

    public static IServiceCollection AddApplicationDbContext(
        this IServiceCollection services,
        string configurationString)
    {
        services.AddDbContext<BaseContext>(options =>
            options.UseSqlServer(configurationString));

        return services;
    }

    public static IServiceCollection AddMappers(this IServiceCollection services, string key)
    {
        services.AddAutoMapper(
            config => config.LicenseKey = key,
            typeof(ContractProfile).Assembly);
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IContractService, ContractService>();
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IFacilityRepository, FacilityRepository>();
        services.AddScoped<ITokenRepository, TokenRepository>();

        return services;
    }

    public static IServiceCollection AddAuthenticationConfigurations(this IServiceCollection services)
    {
        services.AddAuthentication("BasicAuthentication")
        .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

        return services;
    }

    public static IServiceCollection AddApplicationSwaggerGen(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Facilities API", Version = "v1" });

            c.AddSecurityDefinition("Token", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "Enter your access token:",
            });

            c.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Token"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
        });

        return services;
    }
}
