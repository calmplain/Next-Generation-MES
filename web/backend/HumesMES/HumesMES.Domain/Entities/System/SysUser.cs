using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.System;

/// <summary>系统用户 → sys_user</summary>
[Table("sys_user")]
public class SysUser : BaseEntity
{
    [Column("user_name")]         public string    UserName         { get; set; } = "";
    [Column("password_hash")]     public string    PasswordHash     { get; set; } = "";
    [Column("real_name")]         public string?   RealName         { get; set; }
    [Column("job_number")]        public string?   JobNumber        { get; set; }
    [Column("phone")]             public string?   Phone            { get; set; }
    [Column("email")]             public string?   Email            { get; set; }
    [Column("avatar")]            public string?   Avatar           { get; set; }
    [Column("role")]              public string    Role             { get; set; } = "operator";
    [Column("gender")]            public string    Gender           { get; set; } = "male";
    [Column("org_id")]            public long?     OrgId            { get; set; }
    [Column("dept_name")]         public string?   DeptName         { get; set; }
    [Column("production_line")]   public string?   ProductionLine   { get; set; }
    [Column("emergency_contact")] public string?   EmergencyContact { get; set; }
    [Column("cert_status")]       public string    CertStatus       { get; set; } = "none";
    [Column("hire_date")]         public DateOnly? HireDate         { get; set; }
    [Column("schedule_type")]     public string?   ScheduleType     { get; set; }
    [Column("remark")]            public string?   Remark           { get; set; }
    [Column("client_type")]       public string?   ClientType       { get; set; }
    [Column("is_enabled")]        public bool      IsEnabled        { get; set; } = true;
    [Column("last_login_at")]     public DateTime? LastLoginAt      { get; set; }
}
