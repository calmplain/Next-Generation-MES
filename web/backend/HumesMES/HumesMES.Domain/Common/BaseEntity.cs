using System.ComponentModel.DataAnnotations.Schema;

namespace HumesMES.Domain.Common;

/// <summary>所有实体的基类，提供统一的主键和审计字段</summary>
public abstract class BaseEntity
{
    [Column("id")]         public long      Id        { get; set; }
    [Column("created_by")] public string?   CreatedBy { get; set; }
    [Column("created_at")] public DateTime  CreatedAt { get; set; }
    [Column("updated_at")] public DateTime  UpdatedAt { get; set; }
    [Column("is_deleted")] public bool      IsDeleted { get; set; }
}
