namespace TrivedaTemplate.Domain.Entities;

public enum WorkItemStatus
{
    Open = 0,
    InProgress = 1,
    Completed = 2
}

public sealed class WorkItem
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkItemStatus Status { get; private set; } = WorkItemStatus.Open;
    public string OwnerId { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    private WorkItem() { } // Required by EF Core

    public WorkItem(string title, string? description, string ownerId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        OwnerId = ownerId;
    }

    public void Update(string title, string? description, WorkItemStatus status)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Status = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
