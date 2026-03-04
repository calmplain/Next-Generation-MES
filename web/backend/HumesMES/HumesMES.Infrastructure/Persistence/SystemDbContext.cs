using HumesMES.Domain.Entities.Equipment;
using HumesMES.Domain.Entities.System;
using HumesMES.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HumesMES.Infrastructure.Persistence;

/// <summary>
/// 系统管理模块数据库上下文 (mes_system)
/// 负责用户、组织、角色、部门、班次等系统基础数据
/// </summary>
public class SystemDbContext(DbContextOptions<SystemDbContext> options) : DbContext(options)
{
    public DbSet<SysUser>  Users  { get; set; }
    public DbSet<SysOrg>   Orgs   { get; set; }
    public DbSet<SysRole>  Roles  { get; set; }
    public DbSet<SysDept>  Depts  { get; set; }
    public DbSet<SysShift> Shifts { get; set; }

    // 设备管理
    public DbSet<EqWorkshopLine>   WorkshopLines   { get; set; }
    public DbSet<EqDevice>         Devices         { get; set; }
    public DbSet<EqToolPosition>   ToolPositions   { get; set; }
    public DbSet<EqWorkshopDevice> WorkshopDevices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SystemDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
