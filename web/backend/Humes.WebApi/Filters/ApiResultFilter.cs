using System.Reflection;
using System.Text.Json;
using Humes.WebApi.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Humes.WebApi.Filters;

/// <summary>
/// 将 Controller 返回的 ActionResult 包装为统一 ApiResult 结构
/// </summary>
public class ApiResultFilter : IResultFilter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult objectResult) return;
        var value = objectResult.Value;
        if (value is ApiResult) return; // 已经是 ApiResult，不再包装

        var type = value?.GetType() ?? typeof(object);
        var resultType = typeof(ApiResult<>).MakeGenericType(type);
        var instance = Activator.CreateInstance(resultType);
        if (instance == null) return;
        resultType.GetProperty(nameof(ApiResult<object>.Code))!.SetValue(instance, 0);
        resultType.GetProperty(nameof(ApiResult<object>.Message))!.SetValue(instance, "success");
        resultType.GetProperty(nameof(ApiResult<object>.Data))!.SetValue(instance, value);
        resultType.GetProperty(nameof(ApiResult<object>.Timestamp))!.SetValue(instance, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        context.Result = new ObjectResult(instance) { StatusCode = 200 };
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
