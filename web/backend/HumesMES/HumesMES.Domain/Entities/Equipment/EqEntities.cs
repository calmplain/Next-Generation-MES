using System.ComponentModel.DataAnnotations.Schema;
using HumesMES.Domain.Common;

namespace HumesMES.Domain.Entities.Equipment;

/// <summary>车间产线组织 → eq_workshop_line</summary>
[Table("eq_workshop_line")]
public class EqWorkshopLine : BaseEntity
{
    [Column("org_id")]        public long?   OrgId        { get; set; }
    [Column("org_name")]      public string? OrgName      { get; set; }
    [Column("workshop_id")]   public string  WorkshopId   { get; set; } = "";
    [Column("workshop_name")] public string  WorkshopName { get; set; } = "";
    [Column("line_id")]       public string? LineId       { get; set; }
    [Column("line_name")]     public string? LineName     { get; set; }
    [Column("remark")]        public string? Remark       { get; set; }
    [Column("sort_order")]    public int     SortOrder    { get; set; }
}

/// <summary>设备 → eq_device</summary>
[Table("eq_device")]
public class EqDevice : BaseEntity
{
    [Column("org_id")]         public long?   OrgId         { get; set; }
    [Column("org_name")]       public string? OrgName       { get; set; }
    [Column("line_id")]        public string? LineId        { get; set; }
    [Column("line_name")]      public string? LineName      { get; set; }
    [Column("device_no")]      public string  DeviceNo      { get; set; } = "";
    [Column("device_name")]    public string  DeviceName    { get; set; } = "";
    [Column("device_type")]    public string? DeviceType    { get; set; }
    [Column("device_model")]   public string? DeviceModel   { get; set; }
    [Column("device_img")]     public string? DeviceImg     { get; set; }
    [Column("device_status")]  public string  DeviceStatus  { get; set; } = "offline";
    [Column("is_scheduling")]  public bool    IsScheduling  { get; set; }
    [Column("channel")]        public string? Channel       { get; set; }
    [Column("channel_count")]  public int     ChannelCount  { get; set; }
    [Column("device_ip")]      public string? DeviceIp      { get; set; }
    [Column("remark")]         public string? Remark        { get; set; }
}

/// <summary>刀位 → eq_tool_position</summary>
[Table("eq_tool_position")]
public class EqToolPosition
{
    [Column("id")]          public long     Id         { get; set; }
    [Column("device_id")]   public long     DeviceId   { get; set; }
    [Column("tool_name")]   public string   ToolName   { get; set; } = "";
    [Column("tool_no")]     public string   ToolNo     { get; set; } = "";
    [Column("channel")]     public string?  Channel    { get; set; }
    [Column("sort_order")]  public int      SortOrder  { get; set; }
    [Column("created_at")]  public DateTime CreatedAt  { get; set; }
    [Column("updated_at")]  public DateTime UpdatedAt  { get; set; }
}

/// <summary>车间产线-设备绑定 → eq_workshop_device</summary>
[Table("eq_workshop_device")]
public class EqWorkshopDevice
{
    [Column("id")]               public long     Id             { get; set; }
    [Column("workshop_line_id")] public long     WorkshopLineId { get; set; }
    [Column("device_id")]        public long     DeviceId       { get; set; }
    [Column("created_at")]       public DateTime CreatedAt      { get; set; }
}
