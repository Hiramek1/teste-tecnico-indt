using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Bmg.Proposta.Infra.Config.Extensions;

public static class Swagger
{
    public static IServiceCollection AdicionarSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(s =>
        {
            s.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Proposta Service API",
                Version = "v1",
                Description = "API para gerenciamento de propostas de seguro"
            });

            s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            var xmlFile = "Bmg.Proposta.Api.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                s.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }
}