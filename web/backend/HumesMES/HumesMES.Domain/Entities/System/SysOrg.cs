using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.System;

/// <summary>组织机构 → sys_organization</summary>
[Table("sys_organization")]
public class SysOrg : BaseEntity
{
    [Column("org_id")]         public string  OrgId        { get; set; } = "";
    [Column("org_full_name")]  public string  OrgFullName  { get; set; } = "";
    [Column("org_short_name")] public string? OrgShortName { get; set; }
    [Column("org_type")]       public string  OrgType      { get; set; } = "company";
    [Column("parent_id")]      public long?   ParentId     { get; set; }
    [Column("parent_name")]    public string? ParentName   { get; set; }
    [Column("contact_person")] public string? ContactPerson{ get; set; }
    [Column("phone")]          public string? Phone        { get; set; }
    [Column("email")]          public string? Email        { get; set; }
    [Column("tags")]           public string? Tags         { get; set; }
    [Column("description")]    public string? Description  { get; set; }
    [Column("is_enabled")]     public bool    IsEnabled    { get; set; } = true;
    [Column("sort_order")]     public int     SortOrder    { get; set; }
}
