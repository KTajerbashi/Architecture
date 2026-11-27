
namespace Architecture.WebApp;

public static class DependencyInjections
{
    public static WebApplicationBuilder AddWebApp(this WebApplicationBuilder builder, Assembly[] assemblies)
    {


        return builder;
    }

}
