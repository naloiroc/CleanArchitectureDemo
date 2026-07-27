using System.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Application.Interfaces.Repositories;
using Application.Persistence;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Factory 無狀態，可註冊為 Singleton；只用單一連線字串，不做讀寫分離
        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        // 每個 request 一條連線：透過 factory 建立，注入到 UnitOfWork 的建構子
        services.AddScoped<IDbConnection>(sp => sp.GetRequiredService<IDbConnectionFactory>().Create());

        // UnitOfWork 持有連線 + transaction，用 Scoped（每個 request 一條連線）
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}