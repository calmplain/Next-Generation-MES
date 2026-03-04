using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.System;

/// <summary>部门/岗位 → sys_dept</summary>
[Table("sys_dept")]
public class SysDept : BaseEntity
{
    [Column("dept_code")]   public string  DeptCode    { get; set; } = "";
    [Column("dept_name")]   public string  DeptName    { get; set; } = "";
    [Column("parent_id")]   public long?   ParentId    { get; set; }
    [Column("dept_type")]   public string  DeptType    { get; set; } = "dept";
    [Column("org_id")]      public long?   OrgId       { get; set; }
    [Column("org_name")]    public string? OrgName     { get; set; }
    [Column("manager")]     public string? Manager     { get; set; }
    [Column("post_name")]   public string? PostName    { get; set; }
    [Column("sort_order")]  public int     SortOrder   { get; set; }
    [Column("is_enabled")]  public bool    IsEnabled   { get; set; } = true;
    [Column("description")] public string? Description { get; set; }
    [Column("remark")]      public string? Remark      { get; set; }
}
