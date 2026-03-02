using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities.System;

[Table("sys_dept")]
public class SysDept
{
    [Key][Column("id")] public long Id { get; set; }
    [Required][Column("dept_code")][MaxLength(32)] public string DeptCode   { get; set; } = "";
    [Required][Column("dept_name")][MaxLength(64)] public string DeptName   { get; set; } = "";
    [Column("parent_id")]                          public long?  ParentId   { get; set; }
    [Column("dept_type")][MaxLength(32)]           public string DeptType   { get; set; } = "dept";
    [Column("org_id")]                             public long?  OrgId      { get; set; }
    [Column("manager")][MaxLength(64)]             public string? Manager   { get; set; }
    [Column("sort_order")]                         public int    SortOrder  { get; set; }
    [Column("is_enabled")]                         public bool   IsEnabled  { get; set; } = true;
    [Column("description")]                        public string? Description { get; set; }
    [Column("created_by")][MaxLength(64)]          public string? CreatedBy { get; set; }
    [Column("created_at")]                         public DateTime CreatedAt { get; set; }
    [Column("updated_at")]                         public DateTime UpdatedAt { get; set; }
    [Column("is_deleted")]                         public bool   IsDeleted  { get; set; }
}
