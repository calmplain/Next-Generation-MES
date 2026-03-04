using HumesMES.Application.DTOs.Org;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/org")]
[Authorize]
public class OrganizationController(IOrgService orgService) : ControllerBase
{
    /// <summary>分页查询</summary>
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] OrgQuery query, CancellationToken ct)
        => Ok(await orgService.GetPagedAsync(query, ct));

    /// <summary>获取全部（树形组织用）</summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await orgService.GetAllAsync(ct));

    /// <summary>获取单条</summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
        => Ok(await orgService.GetByIdAsync(id, ct));

    /// <summary>新建</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrgCreateRequest request, CancellationToken ct)
        => Ok(await orgService.CreateAsync(request, ct));

    /// <summary>修改</summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] OrgUpdateRequest request, CancellationToken ct)
        => Ok(await orgService.UpdateAsync(id, request, ct));

    /// <summary>批量删除</summary>
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await orgService.DeleteBatchAsync(ids, ct));
}
