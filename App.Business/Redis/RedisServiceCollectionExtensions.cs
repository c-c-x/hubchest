using Microsoft.Extensions.DependencyInjection;

namespace App.Business.Redis;

public static class RedisServiceCollectionExtensions
{
    public static IServiceCollection AddRedisService(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IRedisService>(sp => new RedisService(connectionString));
        return services;
    }
}
