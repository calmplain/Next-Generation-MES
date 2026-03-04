using HumesMES.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController(SystemDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Check()
    {
        var canConnect = await db.Database.CanConnectAsync();
        return Ok(new
        {
            service  = "HumesMES API",
            database = canConnect ? "connected" : "disconnected",
            version  = "2.0.0",
            time     = DateTime.UtcNow
        });
    }
}
