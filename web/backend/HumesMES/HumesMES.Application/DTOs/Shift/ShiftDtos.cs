namespace HumesMES.Application.DTOs.Shift;

public record ShiftQuery(string? ShiftName, bool? IsEnabled, int Page = 1, int PageSize = 20);

public record ShiftCreateRequest(
    string ShiftCode, string ShiftName, string StartTime, string EndTime,
    bool? CrossDay, string? Color, int? RestMinutes, int? WorkMinutes,
    bool? IsEnabled, string? Description, string? Remark);

public record ShiftUpdateRequest(
    string? ShiftName, string? StartTime, string? EndTime,
    bool? CrossDay, string? Color, int? RestMinutes, int? WorkMinutes,
    bool? IsEnabled, string? Description, string? Remark);

public record ShiftListItem(
    long Id, string ShiftCode, string ShiftName,
    string StartTime, string EndTime, bool CrossDay, string Color,
    int RestMinutes, int WorkMinutes, bool IsEnabled,
    string? Description, string? Remark,
    string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt);
