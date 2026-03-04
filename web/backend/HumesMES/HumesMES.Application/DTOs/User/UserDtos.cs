namespace HumesMES.Application.DTOs.User;

// ── 查询 ──────────────────────────────────────────
public record UserQuery(
    string? JobNumber, string? RealName, string? DeptName,
    string? Role, bool? IsEnabled, int Page = 1, int PageSize = 20);

// ── 创建 ──────────────────────────────────────────
public record UserCreateRequest(
    string    UserName,
    string    Password,
    string?   RealName,
    string?   JobNumber,
    string?   Role,
    string?   Gender,
    string?   Phone,
    string?   DeptName,
    string?   ProductionLine,
    string?   EmergencyContact,
    string?   CertStatus,
    DateOnly? HireDate,
    string?   ScheduleType,
    string?   Remark,
    bool?     IsEnabled);

// ── 更新 ──────────────────────────────────────────
public record UserUpdateRequest(
    string?   RealName,
    string?   JobNumber,
    string?   Role,
    string?   Gender,
    string?   Phone,
    string?   DeptName,
    string?   ProductionLine,
    string?   EmergencyContact,
    string?   CertStatus,
    DateOnly? HireDate,
    string?   ScheduleType,
    string?   Remark,
    bool?     IsEnabled);

// ── 批量操作 ──────────────────────────────────────
public record BatchIdsRequest(List<long> Ids);

// ── 重置密码 ──────────────────────────────────────
public record ResetPasswordRequest(string NewPassword);

// ── 列表响应 ──────────────────────────────────────
public record UserListItem(
    long     Id,
    string   UserName,
    string?  RealName,
    string?  JobNumber,
    string   Role,
    string   Gender,
    string?  Phone,
    string?  Avatar,
    string?  DeptName,
    string?  ProductionLine,
    string?  EmergencyContact,
    string   CertStatus,
    DateOnly? HireDate,
    string?  ScheduleType,
    string?  Remark,
    bool     IsEnabled,
    string?  CreatedBy,
    DateTime CreatedAt,
    DateTime UpdatedAt);
