using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Bmg.Contratacao.Infra.Config.Extensions;

public static class Swagger
{
    public static IServiceCollection AdicionarSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Contratacao Service API",
                Version = "v1",
                Description = "API para gerenciamento de contratações de seguro"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            // Include XML comments
            var xmlFile = "Bmg.Contratacao.Api.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }
}