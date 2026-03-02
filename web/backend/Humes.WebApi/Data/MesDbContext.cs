using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Entities;

namespace Humes.WebApi.Data;

/// <summary>
/// MES 主数据库上下文（PostgreSQL）
/// </summary>
public class MesDbContext : DbContext
{
    public MesDbContext(DbContextOptions<MesDbContext> options) : base(options) { }

    public DbSet<SysUser>         SysUsers         => Set<SysUser>();
    public DbSet<SysTerminal>     SysTerminals     => Set<SysTerminal>();
    public DbSet<SysOperationLog> SysOperationLogs => Set<SysOperationLog>();
    public DbSet<SysOrganization> SysOrganizations => Set<SysOrganization>();
    public DbSet<SysUserInfo>     SysUserInfos     => Set<SysUserInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PostgreSQL：主键使用 BIGSERIAL（Identity 自增）
        modelBuilder.UseIdentityByDefaultColumns();

        modelBuilder.Entity<SysUser>(e =>
        {
            e.ToTable("sys_user");
            e.HasKey(x => x.Id);
            e.Property(x => x.UserName).HasMaxLength(64);
            e.Property(x => x.RealName).HasMaxLength(64);
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.Role).HasMaxLength(32);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<SysTerminal>(e =>
        {
            e.ToTable("sys_terminal");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<SysOperationLog>(e =>
        {
            e.ToTable("sys_operation_log");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<SysOrganization>(e =>
        {
            e.ToTable("sys_organization");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<SysUserInfo>(e =>
        {
            e.ToTable("sys_user_info");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
