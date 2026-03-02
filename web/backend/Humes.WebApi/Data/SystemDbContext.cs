using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Entities.System;

namespace Humes.WebApi.Data;

/// <summary>系统管理模块数据库上下文 → mes_system</summary>
public class SystemDbContext : DbContext
{
    public SystemDbContext(DbContextOptions<SystemDbContext> options) : base(options) { }

    public DbSet<SysOrg>   SysOrgs   => Set<SysOrg>();
    public DbSet<SysRole>  SysRoles  => Set<SysRole>();
    public DbSet<SysUser>  SysUsers  => Set<SysUser>();
    public DbSet<SysDept>  SysDepts  => Set<SysDept>();
    public DbSet<SysShift> SysShifts => Set<SysShift>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.UseIdentityByDefaultColumns();

        m.Entity<SysOrg>(e => {
            e.ToTable("sys_organization");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        m.Entity<SysRole>(e => {
            e.ToTable("sys_role");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        m.Entity<SysUser>(e => {
            e.ToTable("sys_user");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        m.Entity<SysDept>(e => {
            e.ToTable("sys_dept");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        m.Entity<SysShift>(e => {
            e.ToTable("sys_shift");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
