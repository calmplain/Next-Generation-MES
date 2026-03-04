using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.System;

/// <summary>班次信息 → sys_shift</summary>
[Table("sys_shift")]
public class SysShift : BaseEntity
{
    [Column("shift_code")]   public string   ShiftCode   { get; set; } = "";
    [Column("shift_name")]   public string   ShiftName   { get; set; } = "";
    [Column("start_time")]   public TimeOnly StartTime   { get; set; }
    [Column("end_time")]     public TimeOnly EndTime     { get; set; }
    [Column("cross_day")]    public bool     CrossDay    { get; set; }
    [Column("color")]        public string   Color       { get; set; } = "#3B5BFC";
    [Column("rest_minutes")] public int      RestMinutes { get; set; }
    [Column("work_minutes")] public int      WorkMinutes { get; set; }
    [Column("is_enabled")]   public bool     IsEnabled   { get; set; } = true;
    [Column("description")]  public string?  Description { get; set; }
    [Column("remark")]       public string?  Remark      { get; set; }
}
