using Xunit;
using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Tests;

public sealed class WorkItemTests
{
    [Fact]
    public void Constructor_TrimsTitle_AndSetsOpenStatus()
    {
        var item = new WorkItem("  Ship MVP  ", "First slice", "user-1");

        Assert.Equal("Ship MVP", item.Title);
        Assert.Equal(WorkItemStatus.Open, item.Status);
        Assert.Equal("user-1", item.OwnerId);
    }

    [Fact]
    public void Constructor_EmptyTitle_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new WorkItem("   ", null, "user-1"));
    }

    [Fact]
    public void Update_ChangesStatus_AndSetsUpdatedTimestamp()
    {
        var item = new WorkItem("Draft", null, "user-1");
        item.Update("Done", "Verified", WorkItemStatus.Completed);

        Assert.Equal(WorkItemStatus.Completed, item.Status);
        Assert.NotNull(item.UpdatedAtUtc);
    }
}
