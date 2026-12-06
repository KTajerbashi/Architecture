using Architecture.Application;
using Architecture.Infrastructure;
using Architecture.Infrastructure.Persistence.Extensions;
using Architecture.ServiceDefaults;
using Architecture.SharedKernel.Extensions;
using Architecture.SharedKernel.SerilogLogger;
using Architecture.WebApi;
using Architecture.WebApp.Components;
using Microsoft.AspNetCore.Components;
using Serilog;

namespace Architecture.WebApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        IConfiguration configuration = builder.Configuration;

        var assemblies = "Architecture".GetAssemblies().ToArray();

        builder.AddWebApp(assemblies);

        builder.AddWebApi(assemblies);

        builder.Services.AddApplication(assemblies);

        builder.Services.AddInfrastructure(configuration);

        builder.Services
            .AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddScoped(sp =>
        {
            var nav = sp.GetRequiredService<NavigationManager>();
            return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
        });

        builder.Host.AddSerilogProvider(configuration, "Serilog");

        var app = builder.Build();

        app.UseSerilogRequestLogging();


        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/app/error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        // صفحه not-found فقط برای مسیرهای Blazor
        app.UseWhen(
            ctx => ctx.Request.Path.StartsWithSegments("/app"),
            branch => branch.UseStatusCodePagesWithReExecute(
                "/app/not-found",
                createScopeForStatusCodePages: true));

        app.MapDefaultEndpoints();
        app.MapStaticAssets();

        app.UseWebApi();   // /api + Swagger

        app.MapRazorComponents<App>()
           .AddInteractiveServerRenderMode();

        // fallback آنگولار
        app.MapFallback(async context =>
        {
            var path = context.Request.Path;

            if (path.StartsWithSegments("/api") ||
                path.StartsWithSegments("/app") ||
                path.StartsWithSegments("/_framework") ||
                path.StartsWithSegments("/_blazor") ||
                path.StartsWithSegments("/_content") ||
                Path.HasExtension(path.Value))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            var indexFile = app.Environment.WebRootFileProvider.GetFileInfo("index.html");

            if (!indexFile.Exists)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsync(
                    "Angular build not found. In development open the Angular app via ng serve (https://localhost:42500).");
                return;
            }

            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.SendFileAsync(indexFile);
        });

        if (app.Environment.IsDevelopment())
        {
            app.MapGet("/debug/routes", (IEnumerable<EndpointDataSource> sources) =>
                string.Join("\n", sources.SelectMany(s => s.Endpoints)
                    .Select(e => e.DisplayName + " => " + (e as RouteEndpoint)?.RoutePattern.RawText)));


            await app.Services.ApplyMigrationAsync();
        }

        await app.RunAsync();
    }
}
