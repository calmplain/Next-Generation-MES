namespace HumesMES.Application.Common;

/// <summary>统一 API 响应结构</summary>
public class ApiResult<T>
{
    public int      Code      { get; init; }
    public string   Message   { get; init; } = "success";
    public T?       Data      { get; init; }
    public long     Timestamp { get; init; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public static ApiResult<T> Ok(T? data = default, string message = "success")
        => new() { Code = 0, Message = message, Data = data };

    public static ApiResult<T> Fail(int code, string message, T? data = default)
        => new() { Code = code, Message = message, Data = data };
}

/// <summary>无泛型版本，用于无返回体的接口</summary>
public class ApiResult : ApiResult<object?>
{
    public static ApiResult Ok(string message = "success")
        => new() { Code = 0, Message = message };

    public static ApiResult Fail(int code, string message)
        => new() { Code = code, Message = message };
}

/// <summary>统一分页结果</summary>
public class PagedResult<T>
{
    public List<T> Items    { get; init; } = new();
    public int     Total    { get; init; }
    public int     Page     { get; init; }
    public int     PageSize { get; init; }
    public int     TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 0;
}
