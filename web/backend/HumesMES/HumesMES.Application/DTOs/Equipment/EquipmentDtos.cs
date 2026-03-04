namespace HumesMES.Application.DTOs.Equipment;

// ─── 设备组织 DTO ─────────────────────────────────────────────
public record WorkshopLineQuery(
    string? WorkshopName, string? LineName, long? OrgId,
    int Page = 1, int PageSize = 20);

public record WorkshopLineCreateRequest(
    long?   OrgId, string? OrgName,
    string  WorkshopId, string WorkshopName,
    string? LineId, string? LineName,
    string? Remark, int SortOrder = 0,
    List<long>? DeviceIds = null);

public record WorkshopLineUpdateRequest(
    long?   OrgId, string? OrgName,
    string? WorkshopId, string? WorkshopName,
    string? LineId, string? LineName,
    string? Remark, int? SortOrder,
    List<long>? DeviceIds = null);

public record WorkshopLineListItem(
    long    Id,
    long?   OrgId,  string? OrgName,
    string  WorkshopId, string WorkshopName,
    string? LineId, string? LineName,
    string? Remark, int SortOrder,
    string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt,
    List<long> BoundDeviceIds);

public record WorkshopTreeNode(
    string WorkshopId, string WorkshopName,
    List<WorkshopLineNode> Lines);

public record WorkshopLineNode(
    long Id, string? LineId, string? LineName,
    List<long> BoundDeviceIds);

// ─── 设备 DTO ─────────────────────────────────────────────────
public record DeviceQuery(
    long?   OrgId, string? DeviceNo, string? DeviceName,
    string? DeviceType, int Page = 1, int PageSize = 20);

public record DeviceCreateRequest(
    long?   OrgId, string? OrgName, string? LineId, string? LineName,
    string  DeviceNo, string DeviceName,
    string? DeviceType, string? DeviceModel,
    bool?   IsScheduling, string? Channel, int? ChannelCount,
    string? DeviceIp, string? Remark);

public record DeviceUpdateRequest(
    long?   OrgId, string? OrgName, string? LineId, string? LineName,
    string? DeviceNo, string? DeviceName,
    string? DeviceType, string? DeviceModel,
    bool?   IsScheduling, string? Channel, int? ChannelCount,
    string? DeviceIp, string? Remark);

public record DeviceListItem(
    long    Id, long?   OrgId, string? OrgName,
    string? LineId, string? LineName,
    string  DeviceNo, string DeviceName,
    string? DeviceType, string? DeviceModel, string? DeviceImg,
    string  DeviceStatus, bool IsScheduling,
    string? Channel, int ChannelCount, string? DeviceIp,
    string? Remark, string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt);

public record DeviceSimpleItem(long Id, string DeviceNo, string DeviceName, string? DeviceType);

// 设备图片上传响应
public record DeviceImgResponse(string Url);

// ─── 刀位 DTO ─────────────────────────────────────────────────
public record ToolPositionItem(
    long Id, long DeviceId, string ToolName, string ToolNo,
    string? Channel, int SortOrder);

public record ToolPositionSaveRequest(
    string ToolName, string ToolNo, string? Channel, int SortOrder);
