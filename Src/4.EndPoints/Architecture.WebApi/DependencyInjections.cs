using System.Reflection;
using Architecture.ServiceDefaults;
using Microsoft.OpenApi;

namespace Architecture.WebApi;

public static class DependencyInjections
{
    public static WebApplicationBuilder AddWebApi(this WebApplicationBuilder builder)
    {
        builder.AddServiceDefaults();

        // کنترلرها حتی وقتی WebApi داخل پروسس WebApp میزبانی شود پیدا می‌شوند
        builder.Services
            .AddControllers()
            .AddApplicationPart(typeof(DependencyInjections).Assembly);

        // Swashbuckle v10: از AddOpenApi / MapOpenApi استفاده نکنید
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "My WebApi",
                Version = "v1",
                Description = "Sample API on .NET 10"
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT token"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        return builder;
    }

    public static WebApplication UseWebApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My WebApi v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.MapControllers();
        return app;
    }
}
