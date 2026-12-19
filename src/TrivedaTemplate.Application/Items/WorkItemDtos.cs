using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Application.Items;

public sealed record WorkItemDto(
    Guid Id,
    string Title,
    string? Description,
    WorkItemStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc
);

public sealed record CreateWorkItemRequest(string Title, string? Description);

public sealed record UpdateWorkItemRequest(
    string Title,
    string? Description,
    WorkItemStatus Status
);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
