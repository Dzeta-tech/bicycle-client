using Dzeta.Bicycle.Client.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Dzeta.Bicycle.Client;

/// <summary>
///     Extension methods for adding Bicycle payment processor client to service collection
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Adds Bicycle payment processor client with configuration
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configureOptions">Configuration action</param>
    /// <returns>Service collection</returns>
    public static IServiceCollection AddBicyclePaymentClient(
        this IServiceCollection services,
        Action<PaymentProcessorConfig> configureOptions)
    {
        if (configureOptions == null)
            throw new ArgumentNullException(nameof(configureOptions));

        services.Configure(configureOptions);

        services.AddScoped<IBicyclePaymentClient>(provider =>
        {
            PaymentProcessorConfig? config = provider.GetRequiredService<IOptions<PaymentProcessorConfig>>().Value;
            ILogger<BicyclePaymentClient>? logger = provider.GetRequiredService<ILogger<BicyclePaymentClient>>();
            return new BicyclePaymentClient(config, logger);
        });

        return services;
    }

    /// <summary>
    ///     Adds Bicycle payment processor client with direct configuration
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="config">Payment processor configuration</param>
    /// <returns>Service collection</returns>
    public static IServiceCollection AddBicyclePaymentClient(
        this IServiceCollection services,
        PaymentProcessorConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        services.AddSingleton(config);

        services.AddScoped<IBicyclePaymentClient>(provider =>
        {
            ILogger<BicyclePaymentClient> logger = provider.GetRequiredService<ILogger<BicyclePaymentClient>>();
            return new BicyclePaymentClient(config, logger);
        });

        return services;
    }

    /// <summary>
    ///     Adds Bicycle payment processor client with configuration from appsettings
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="sectionName">Configuration section name (default: "BicyclePaymentProcessor")</param>
    /// <returns>Service collection</returns>
    public static IServiceCollection AddBicyclePaymentClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "BicyclePaymentProcessor")
    {
        if (configuration == null)
            throw new ArgumentNullException(nameof(configuration));

        services.Configure<PaymentProcessorConfig>(configuration.GetSection(sectionName));

        services.AddScoped<IBicyclePaymentClient>(provider =>
        {
            PaymentProcessorConfig config = provider.GetRequiredService<IOptions<PaymentProcessorConfig>>().Value;
            ILogger<BicyclePaymentClient> logger = provider.GetRequiredService<ILogger<BicyclePaymentClient>>();
            return new BicyclePaymentClient(config, logger);
        });

        return services;
    }
}