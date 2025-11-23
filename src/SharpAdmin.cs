using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Sharp.Shared;
using SharpAdmin.Interfaces;
using SharpAdmin.Managers;
using SharpAdmin.Models.Configuration;

namespace SharpAdmin;

public class SharpAdmin : IModSharpModule
{
    public string DisplayName => "SharpAdmin";
    public string DisplayAuthor => "menn";
    private readonly ILogger<SharpAdmin> _logger;
    private readonly ServiceProvider _serviceProvider;
    private readonly ISharedSystem _sharedSystem;

    public SharpAdmin(
        ISharedSystem sharedSystem,
        string dllPath,
        string sharpPath,
        Version version,
        IConfiguration coreConfiguration,
        bool hotReload
    )
    {
        ArgumentNullException.ThrowIfNull(dllPath);
        ArgumentNullException.ThrowIfNull(sharpPath);
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(coreConfiguration);

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(dllPath, "Configuration.json"), false, false)
            .Build();

        var services = new ServiceCollection();

        _sharedSystem = sharedSystem;

        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton(sharedSystem.GetLoggerFactory());
        services.TryAdd(ServiceDescriptor.Singleton(typeof(ILogger<>), typeof(Logger<>)));
        services.Configure<DbConfiguration>(configuration.GetSection("Database"));

        services.AddScoped<DatabaseManager>();
        services.AddScoped<PunishmentManager>();

        _logger = sharedSystem.GetLoggerFactory().CreateLogger<SharpAdmin>();
        _serviceProvider = services.BuildServiceProvider();
    }

    public bool Init()
    {
        _logger.LogInformation("SharpAdmin Init");

        InitManagers();
        return true;
    }

    public void Shutdown()
    {
        _logger.LogInformation("SharpAdmin Shutdown");

        ShutdownManagers();
    }

    private void InitManagers()
    {
        foreach (var manager in _serviceProvider.GetServices<IManager>())
        {
            try
            {
                manager.Init();
            }
            catch (Exception e)
            {
                if (e is NotImplementedException)
                    continue;
                _logger.LogError(
                    e,
                    "Error initializing manager {ManagerType}",
                    manager.GetType().FullName
                );
            }
        }
    }

    private void ShutdownManagers()
    {
        foreach (var manager in _serviceProvider.GetServices<IManager>())
        {
            try
            {
                manager.Shutdown();
            }
            catch (Exception e)
            {
                if (e is NotImplementedException)
                    continue;
                _logger.LogError(
                    e,
                    "Error shutting down manager {ManagerType}",
                    manager.GetType().FullName
                );
            }
        }
    }
}
