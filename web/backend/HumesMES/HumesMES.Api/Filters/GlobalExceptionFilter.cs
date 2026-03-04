using HumesMES.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HumesMES.Api.Filters;

/// <summary>全局异常处理过滤器 —— 统一返回 ApiResult 结构</summary>
public class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        logger.LogError(context.Exception, "未处理的异常: {Message}", context.Exception.Message);
        context.Result = new ObjectResult(ApiResult.Fail(500, "服务器内部错误，请联系管理员"))
        {
            StatusCode = 500
        };
        context.ExceptionHandled = true;
    }
}
