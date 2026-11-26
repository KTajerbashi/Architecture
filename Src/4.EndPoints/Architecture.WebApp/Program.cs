using Architecture.ServiceDefaults;
using Architecture.Application;
using Architecture.Infrastructure;
using Architecture.WebApi;
using Architecture.WebApp.Components;
using Microsoft.AspNetCore.Components;

namespace Architecture.WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // AddServiceDefaults داخل AddWebApi صدا زده می‌شود؛ دوباره صدا نزنید
        builder.AddWebApi();

        builder.Services.AddInfrastructure();

        builder.Services.AddApplication();

        builder.Services
            .AddRazorComponents()
            .AddInteractiveServerComponents();

        // HttpClient که به همین سرور (همان پورت) اشاره می‌کند
        builder.Services.AddScoped(sp =>
        {
            var nav = sp.GetRequiredService<NavigationManager>();
            return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapStaticAssets();

        app.UseWebApi();   // Swagger + MapControllers

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.UseWhen(
            ctx => !ctx.Request.Path.StartsWithSegments("/api"),
            branch => branch.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

        app.Run();
    }
}
