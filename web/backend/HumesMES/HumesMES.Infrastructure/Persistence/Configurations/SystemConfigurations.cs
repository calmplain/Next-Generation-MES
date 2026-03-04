using HumesMES.Domain.Entities.Equipment;
using HumesMES.Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HumesMES.Infrastructure.Persistence.Configurations;

internal class SysUserConfiguration : IEntityTypeConfiguration<SysUser>
{
    public void Configure(EntityTypeBuilder<SysUser> b)
    {
        b.ToTable("sys_user");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.UserName).IsRequired().HasMaxLength(64);
        b.Property(x => x.PasswordHash).IsRequired().HasMaxLength(256);
        b.Property(x => x.RealName).HasMaxLength(64);
        b.Property(x => x.JobNumber).HasMaxLength(32);
        b.Property(x => x.Phone).HasMaxLength(32);
        b.Property(x => x.Email).HasMaxLength(128);
        b.Property(x => x.Role).HasMaxLength(32).HasDefaultValue("operator");
        b.Property(x => x.Gender).HasMaxLength(16).HasDefaultValue("male");
        b.Property(x => x.CertStatus).HasMaxLength(16).HasDefaultValue("none");
        b.HasIndex(x => x.UserName).IsUnique();
        b.HasIndex(x => x.JobNumber);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class SysOrgConfiguration : IEntityTypeConfiguration<SysOrg>
{
    public void Configure(EntityTypeBuilder<SysOrg> b)
    {
        b.ToTable("sys_organization");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.OrgId).IsRequired().HasMaxLength(32);
        b.Property(x => x.OrgFullName).IsRequired().HasMaxLength(128);
        b.Property(x => x.OrgShortName).HasMaxLength(64);
        b.Property(x => x.OrgType).IsRequired().HasMaxLength(32).HasDefaultValue("company");
        b.Property(x => x.ContactPerson).HasMaxLength(64);
        b.Property(x => x.Phone).HasMaxLength(32);
        b.Property(x => x.Email).HasMaxLength(128);
        b.Property(x => x.Tags).HasMaxLength(256);
        b.Property(x => x.Description).HasMaxLength(512);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class SysRoleConfiguration : IEntityTypeConfiguration<SysRole>
{
    public void Configure(EntityTypeBuilder<SysRole> b)
    {
        b.ToTable("sys_role");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.RoleCode).IsRequired().HasMaxLength(32);
        b.Property(x => x.RoleName).IsRequired().HasMaxLength(64);
        b.Property(x => x.RoleType).HasMaxLength(32).HasDefaultValue("business");
        b.Property(x => x.Description).HasMaxLength(256);
        b.Property(x => x.Remark).HasMaxLength(512);
        b.HasIndex(x => x.RoleCode).IsUnique();
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class SysDeptConfiguration : IEntityTypeConfiguration<SysDept>
{
    public void Configure(EntityTypeBuilder<SysDept> b)
    {
        b.ToTable("sys_dept");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.DeptCode).IsRequired().HasMaxLength(32);
        b.Property(x => x.DeptName).IsRequired().HasMaxLength(64);
        b.Property(x => x.DeptType).HasMaxLength(32).HasDefaultValue("dept");
        b.Property(x => x.Manager).HasMaxLength(64);
        b.Property(x => x.PostName).HasMaxLength(64);
        b.Property(x => x.OrgName).HasMaxLength(128);
        b.Property(x => x.Remark).HasMaxLength(512);
        b.HasIndex(x => x.DeptCode).IsUnique();
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class SysShiftConfiguration : IEntityTypeConfiguration<SysShift>
{
    public void Configure(EntityTypeBuilder<SysShift> b)
    {
        b.ToTable("sys_shift");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.ShiftCode).IsRequired().HasMaxLength(32);
        b.Property(x => x.ShiftName).IsRequired().HasMaxLength(64);
        b.Property(x => x.Color).HasMaxLength(32).HasDefaultValue("#3B5BFC");
        b.Property(x => x.Description).HasMaxLength(256);
        b.Property(x => x.Remark).HasMaxLength(512);
        b.HasIndex(x => x.ShiftCode).IsUnique();
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

// ─── 设备模块配置 ────────────────────────────────────────────────
internal class EqWorkshopLineConfiguration : IEntityTypeConfiguration<EqWorkshopLine>
{
    public void Configure(EntityTypeBuilder<EqWorkshopLine> b)
    {
        b.ToTable("eq_workshop_line");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.WorkshopId).IsRequired().HasMaxLength(32);
        b.Property(x => x.WorkshopName).IsRequired().HasMaxLength(64);
        b.Property(x => x.LineId).HasMaxLength(32);
        b.Property(x => x.LineName).HasMaxLength(64);
        b.Property(x => x.OrgName).HasMaxLength(128);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class EqDeviceConfiguration : IEntityTypeConfiguration<EqDevice>
{
    public void Configure(EntityTypeBuilder<EqDevice> b)
    {
        b.ToTable("eq_device");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.DeviceNo).IsRequired().HasMaxLength(64);
        b.Property(x => x.DeviceName).IsRequired().HasMaxLength(128);
        b.Property(x => x.DeviceType).HasMaxLength(64);
        b.Property(x => x.DeviceModel).HasMaxLength(64);
        b.Property(x => x.DeviceImg).HasMaxLength(512);
        b.Property(x => x.DeviceStatus).HasMaxLength(16).HasDefaultValue("offline");
        b.Property(x => x.Channel).HasMaxLength(64);
        b.Property(x => x.DeviceIp).HasMaxLength(64);
        b.Property(x => x.OrgName).HasMaxLength(128);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal class EqToolPositionConfiguration : IEntityTypeConfiguration<EqToolPosition>
{
    public void Configure(EntityTypeBuilder<EqToolPosition> b)
    {
        b.ToTable("eq_tool_position");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
        b.Property(x => x.ToolName).IsRequired().HasMaxLength(64);
        b.Property(x => x.ToolNo).IsRequired().HasMaxLength(32);
        b.Property(x => x.Channel).HasMaxLength(64);
    }
}

internal class EqWorkshopDeviceConfiguration : IEntityTypeConfiguration<EqWorkshopDevice>
{
    public void Configure(EntityTypeBuilder<EqWorkshopDevice> b)
    {
        b.ToTable("eq_workshop_device");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityColumn();
    }
}
