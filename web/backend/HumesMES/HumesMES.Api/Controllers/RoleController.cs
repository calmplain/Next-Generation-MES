using HumesMES.Application.DTOs.Role;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/role")]
[Authorize]
public class RoleController(IRoleService roleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] RoleQuery query, CancellationToken ct)
        => Ok(await roleService.GetPagedAsync(query, ct));

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await roleService.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RoleCreateRequest request, CancellationToken ct)
        => Ok(await roleService.CreateAsync(request, ct));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] RoleUpdateRequest request, CancellationToken ct)
        => Ok(await roleService.UpdateAsync(id, request, ct));

    [HttpPut("{id:long}/permissions")]
    public async Task<IActionResult> SetPermissions(long id, [FromBody] SetPermissionsRequest request, CancellationToken ct)
        => Ok(await roleService.SetPermissionsAsync(id, request, ct));

    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await roleService.DeleteBatchAsync(ids, ct));
}
