using Microsoft.AspNetCore.Mvc;
using Humes.WebApi.Common;
using Humes.WebApi.Data;

namespace Humes.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly MesDbContext _db;

    public HealthController(MesDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 健康检查，用于负载均衡与部署探测
    /// </summary>
    [HttpGet]
    public ApiResult<object> Get()
    {
        return ApiResult<object>.Ok(new
        {
            status = "ok",
            service = "Humes.MES.Api",
            time = DateTime.UtcNow
        });
    }

    /// <summary>
    /// 数据库连通性检查
    /// </summary>
    [HttpGet("db")]
    public async Task<ApiResult<object>> Db(CancellationToken ct)
    {
        try
        {
            var canConnect = await _db.Database.CanConnectAsync(ct);
            return ApiResult<object>.Ok(new { connected = canConnect });
        }
        catch (Exception ex)
        {
            return ApiResult<object>.Fail(500, "数据库连接失败: " + ex.Message);
        }
    }
}
