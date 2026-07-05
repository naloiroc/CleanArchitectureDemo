using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Application.Persistence;
using Infrastructure.Persistence;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Factory 無狀態，可註冊為 Singleton
        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(""));

        // UnitOfWork 持有連線 + transaction，用 Scoped（每個 request 一條連線）
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        return services;
    }    
}