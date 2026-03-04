using HumesMES.Application.DTOs.Dept;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/dept")]
[Authorize]
public class DeptController(IDeptService deptService) : ControllerBase
{
    [HttpGet("tree")]
    public async Task<IActionResult> GetTree(CancellationToken ct)
        => Ok(await deptService.GetTreeAsync(ct));

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] DeptQuery query, CancellationToken ct)
        => Ok(await deptService.GetPagedAsync(query, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DeptCreateRequest request, CancellationToken ct)
        => Ok(await deptService.CreateAsync(request, ct));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] DeptUpdateRequest request, CancellationToken ct)
        => Ok(await deptService.UpdateAsync(id, request, ct));

    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await deptService.DeleteBatchAsync(ids, ct));
}
