using Architecture.ServiceDefaults;
using Architecture.SharedKernel.ScrutorDI;
using Architecture.WebApi.Configuration.Swagger;
using Architecture.WebApi.Providers;

namespace Architecture.WebApi;

public static class DependencyInjections
{
    public static WebApplicationBuilder AddWebApi(this WebApplicationBuilder builder, Assembly[] assemblies)
    {
        builder.Services.AddHttpContextAccessor();

        builder.AddServiceDefaults();

        // کنترلرها حتی وقتی WebApi داخل پروسس WebApp میزبانی شود پیدا می‌شوند
        builder.Services
            .AddControllers()
            .AddApplicationPart(typeof(DependencyInjections).Assembly);

        builder.Services.AddSwagger();

        builder.Services.AddScrutorProvider(assemblies);

        builder.Services.AddWebApiProviders();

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
