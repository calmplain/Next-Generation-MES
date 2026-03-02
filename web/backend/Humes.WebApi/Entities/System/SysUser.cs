using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities.System;

[Table("sys_user")]
public class SysUser
{
    [Key][Column("id")] public long Id { get; set; }
    [Required][Column("user_name")][MaxLength(64)]    public string  UserName     { get; set; } = "";
    [Required][Column("password_hash")][MaxLength(256)] public string PasswordHash { get; set; } = "";
    [Column("real_name")][MaxLength(64)]              public string? RealName     { get; set; }
    [Column("phone")][MaxLength(20)]                  public string? Phone        { get; set; }
    [Column("email")][MaxLength(128)]                 public string? Email        { get; set; }
    [Column("avatar")][MaxLength(512)]                public string? Avatar       { get; set; }
    [Column("role")][MaxLength(32)]                   public string  Role         { get; set; } = "operator";
    [Column("org_id")]                                public long?   OrgId        { get; set; }
    [Column("client_type")][MaxLength(16)]            public string? ClientType   { get; set; }
    [Column("is_enabled")]                            public bool    IsEnabled    { get; set; } = true;
    [Column("last_login_at")]                         public DateTime? LastLoginAt { get; set; }
    [Column("created_by")][MaxLength(64)]             public string? CreatedBy    { get; set; }
    [Column("created_at")]                            public DateTime CreatedAt   { get; set; }
    [Column("updated_at")]                            public DateTime UpdatedAt   { get; set; }
    [Column("is_deleted")]                            public bool    IsDeleted    { get; set; }
}
