using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities.System;

[Table("sys_shift")]
public class SysShift
{
    [Key][Column("id")] public long Id { get; set; }
    [Required][Column("shift_code")][MaxLength(32)] public string ShiftCode   { get; set; } = "";
    [Required][Column("shift_name")][MaxLength(64)] public string ShiftName   { get; set; } = "";
    [Column("start_time")]                          public TimeOnly StartTime  { get; set; }
    [Column("end_time")]                            public TimeOnly EndTime    { get; set; }
    [Column("cross_day")]                           public bool    CrossDay   { get; set; }
    [Column("color")][MaxLength(16)]                public string  Color      { get; set; } = "#3B5BFC";
    [Column("is_enabled")]                          public bool    IsEnabled  { get; set; } = true;
    [Column("description")]                         public string? Description { get; set; }
    [Column("created_by")][MaxLength(64)]           public string? CreatedBy  { get; set; }
    [Column("created_at")]                          public DateTime CreatedAt  { get; set; }
    [Column("updated_at")]                          public DateTime UpdatedAt  { get; set; }
    [Column("is_deleted")]                          public bool    IsDeleted   { get; set; }
}
