using Microsoft.EntityFrameworkCore;
using TrivedaTemplate.Application.Abstractions;
using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Application.Items;

public sealed class WorkItemService(
    IAppDbContext db,
    IBackgroundJobQueue jobQueue
)
{
    public async Task<PagedResult<WorkItemDto>> GetPagedAsync(
        string ownerId,
        WorkItemStatus? status,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = db.WorkItems
            .AsNoTracking()
            .Where(x => x.OwnerId == ownerId);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new WorkItemDto(
                x.Id,
                x.Title,
                x.Description,
                x.Status,
                x.CreatedAtUtc,
                x.UpdatedAtUtc))
            .ToListAsync(ct);

        var result = new PagedResult<WorkItemDto>(items, total, page, pageSize);
        return result;
    }

    public async Task<WorkItemDto> CreateAsync(
        string ownerId,
        CreateWorkItemRequest request,
        CancellationToken ct)
    {
        var item = new WorkItem(request.Title, request.Description, ownerId);
        db.WorkItems.Add(item);
        await db.SaveChangesAsync(ct);

        var dto = new WorkItemDto(
            item.Id, item.Title, item.Description,
            item.Status, item.CreatedAtUtc, item.UpdatedAtUtc);
        await jobQueue.EnqueueAsync($"item.created:{item.Id}", ct);

        return dto;
    }

    public async Task<WorkItemDto?> UpdateAsync(
        string ownerId,
        Guid id,
        UpdateWorkItemRequest request,
        CancellationToken ct)
    {
        var item = await db.WorkItems
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId, ct);

        if (item is null)
            return null;

        item.Update(request.Title, request.Description, request.Status);
        await db.SaveChangesAsync(ct);

        var dto = new WorkItemDto(
            item.Id, item.Title, item.Description,
            item.Status, item.CreatedAtUtc, item.UpdatedAtUtc);
        return dto;
    }

    public async Task<bool> DeleteAsync(string ownerId, Guid id, CancellationToken ct)
    {
        var item = await db.WorkItems
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId, ct);

        if (item is null)
            return false;

        db.WorkItems.Remove(item);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
