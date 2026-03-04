using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Repositories;
using HumesMES.Infrastructure.Persistence;
using HumesMES.Infrastructure.Repositories;
using HumesMES.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HumesMES.Infrastructure.Extensions;

/// <summary>将 Infrastructure 层所有服务注册到 DI 容器</summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ── 数据库 ──────────────────────────────────────────
        services.AddDbContext<SystemDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("System"),
                npgsql => npgsql.MigrationsAssembly("HumesMES.Infrastructure")));

        // ── 仓储 ────────────────────────────────────────────
        services.AddScoped<IUserRepository,  UserRepository>();
        services.AddScoped<IOrgRepository,   OrgRepository>();
        services.AddScoped<IRoleRepository,  RoleRepository>();
        services.AddScoped<IDeptRepository,  DeptRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();

        // ── 安全 ────────────────────────────────────────────
        services.AddHttpContextAccessor();
        services.AddScoped<IPasswordHasher,  BcryptPasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<CurrentUserService>();

        return services;
    }
}
