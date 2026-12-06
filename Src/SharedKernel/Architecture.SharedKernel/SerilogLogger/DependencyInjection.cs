
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;

namespace Architecture.SharedKernel.SerilogLogger;

public static class DependencyInjection
{
    public static IHostBuilder AddSerilogProvider(
        this IHostBuilder hostBuilder,
        IConfiguration configuration,
        string sectionName = "Serilog")
    {
        ArgumentNullException.ThrowIfNull(hostBuilder);
        ArgumentNullException.ThrowIfNull(configuration);

        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(
                configuration.GetSection(sectionName))
            .Enrich.FromLogContext();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            loggerConfiguration.WriteTo.MSSqlServer(
                connectionString: connectionString,

                sinkOptions: new MSSqlServerSinkOptions
                {
                    TableName = "Logs",
                    SchemaName = "Log",
                    AutoCreateSqlTable = true,
                    BatchPostingLimit = 50,
                    BatchPeriod = TimeSpan.FromSeconds(5)
                },

                restrictedToMinimumLevel: LogEventLevel.Warning
            );
        }

        var logger = loggerConfiguration.CreateLogger();

        hostBuilder.UseSerilog(logger, dispose: true);

        return hostBuilder;
    }
}
