using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.System;

/// <summary>系统角色 → sys_role</summary>
[Table("sys_role")]
public class SysRole : BaseEntity
{
    [Column("role_code")]   public string  RoleCode    { get; set; } = "";
    [Column("role_name")]   public string  RoleName    { get; set; } = "";
    [Column("role_type")]   public string  RoleType    { get; set; } = "business";
    [Column("permissions")] public string? Permissions { get; set; }
    [Column("description")] public string? Description { get; set; }
    [Column("remark")]      public string? Remark      { get; set; }
    [Column("is_enabled")]  public bool    IsEnabled   { get; set; } = true;
    [Column("sort_order")]  public int     SortOrder   { get; set; }
}
