namespace Humes.WebApi.Common;

/// <summary>
/// 统一 API 响应结构，便于前端与 APP/终端 一致处理
/// </summary>
public class ApiResult<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public long? Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public static ApiResult<T> Ok(T? data = default, string message = "success")
    {
        return new ApiResult<T> { Code = 0, Message = message, Data = data };
    }

    public static ApiResult<T> Fail(int code, string message, T? data = default)
    {
        return new ApiResult<T> { Code = code, Message = message, Data = data };
    }
}

/// <summary>
/// 无泛型版本，用于无返回体的接口
/// </summary>
public class ApiResult : ApiResult<object?>
{
    public new static ApiResult Ok(string message = "success")
    {
        return new ApiResult { Code = 0, Message = message, Data = null };
    }

    public new static ApiResult Fail(int code, string message)
    {
        return new ApiResult { Code = code, Message = message, Data = null };
    }
}
