using Microsoft.Extensions.DependencyInjection;
using templateMCP.Configuration;
using templateMCP.Interfaces;
using templateMCP.Tools;

namespace templateMCP.Extensions;

/// <summary>
/// Extension methods for registering MCP services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds template MCP services to the DI container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddTemplateMcp(this IServiceCollection services)
    {
        // Register core services
        services.AddSingleton<IAppConfigurationProvider, AppConfigurationProvider>();

        // Register tools for MCP
        services.AddSingleton<SampleTools>();

        return services;
    }

    /// <summary>
    /// Adds template MCP tools to the DI container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddSampleTools(this IServiceCollection services)
    {
        services.AddTransient<ISampleTools, SampleTools>();
        return services;
    }
}
