using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities;

[Table("sys_operation_log")]
public class SysOperationLog
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("user_id")]
    public long? UserId { get; set; }

    [Column("client_type")]
    [MaxLength(16)]
    public string? ClientType { get; set; }

    [Column("module")]
    [MaxLength(64)]
    public string? Module { get; set; }

    [Column("action")]
    [MaxLength(64)]
    public string? Action { get; set; }

    [Column("content")]
    [MaxLength(512)]
    public string? Content { get; set; }

    [Column("ip")]
    [MaxLength(64)]
    public string? Ip { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
