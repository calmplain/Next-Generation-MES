using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities.System;

[Table("sys_organization")]
public class SysOrg
{
    [Key][Column("id")] public long Id { get; set; }
    [Required][Column("org_id")][MaxLength(32)]   public string OrgId       { get; set; } = "";
    [Required][Column("org_full_name")][MaxLength(128)] public string OrgFullName { get; set; } = "";
    [Column("org_short_name")][MaxLength(64)]  public string? OrgShortName { get; set; }
    [Column("org_type")][MaxLength(32)]        public string  OrgType      { get; set; } = "company";
    [Column("parent_id")]                      public long?   ParentId     { get; set; }
    [Column("parent_name")][MaxLength(128)]    public string? ParentName   { get; set; }
    [Column("contact_person")][MaxLength(64)]  public string? ContactPerson{ get; set; }
    [Column("phone")][MaxLength(20)]           public string? Phone        { get; set; }
    [Column("email")][MaxLength(128)]          public string? Email        { get; set; }
    [Column("tags")][MaxLength(256)]           public string? Tags         { get; set; }
    [Column("description")]                    public string? Description  { get; set; }
    [Column("is_enabled")]                     public bool    IsEnabled    { get; set; } = true;
    [Column("sort_order")]                     public int     SortOrder    { get; set; }
    [Column("created_by")][MaxLength(64)]      public string? CreatedBy    { get; set; }
    [Column("created_at")]                     public DateTime CreatedAt   { get; set; }
    [Column("updated_at")]                     public DateTime UpdatedAt   { get; set; }
    [Column("is_deleted")]                     public bool    IsDeleted    { get; set; }
}
