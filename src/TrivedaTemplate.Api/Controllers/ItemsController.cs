using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrivedaTemplate.Application.Items;
using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/items")]
public sealed class ItemsController(WorkItemService service) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException("Missing user claim.");

    [HttpGet]
    public async Task<ActionResult<PagedResult<WorkItemDto>>> GetAll(
        [FromQuery] WorkItemStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await service.GetPagedAsync(CurrentUserId, status, page, pageSize, ct));

    [HttpPost]
    public async Task<ActionResult<WorkItemDto>> Create(
        [FromBody] CreateWorkItemRequest request,
        CancellationToken ct)
    {
        var created = await service.CreateAsync(CurrentUserId, request, ct);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkItemDto>> Update(
        Guid id,
        [FromBody] UpdateWorkItemRequest request,
        CancellationToken ct)
    {
        var updated = await service.UpdateAsync(CurrentUserId, id, request, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await service.DeleteAsync(CurrentUserId, id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
