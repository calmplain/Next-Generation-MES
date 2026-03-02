using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities;

[Table("sys_terminal")]
public class SysTerminal
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("terminal_code")]
    [MaxLength(64)]
    public string TerminalCode { get; set; } = string.Empty;

    [Column("terminal_name")]
    [MaxLength(128)]
    public string? TerminalName { get; set; }

    [Column("location")]
    [MaxLength(256)]
    public string? Location { get; set; }

    [Required]
    [Column("status")]
    [MaxLength(16)]
    public string Status { get; set; } = "offline";

    [Column("last_heartbeat_at")]
    public DateTime? LastHeartbeatAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [Column("is_deleted")]
    public bool IsDeleted { get; set; }
}
