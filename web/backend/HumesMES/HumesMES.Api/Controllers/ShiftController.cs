using HumesMES.Application.DTOs.Shift;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/shift")]
[Authorize]
public class ShiftController(IShiftService shiftService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] ShiftQuery query, CancellationToken ct)
        => Ok(await shiftService.GetPagedAsync(query, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ShiftCreateRequest request, CancellationToken ct)
        => Ok(await shiftService.CreateAsync(request, ct));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] ShiftUpdateRequest request, CancellationToken ct)
        => Ok(await shiftService.UpdateAsync(id, request, ct));

    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await shiftService.DeleteBatchAsync(ids, ct));
}
