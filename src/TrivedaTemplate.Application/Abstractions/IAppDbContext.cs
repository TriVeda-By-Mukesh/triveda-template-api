using Microsoft.EntityFrameworkCore;
using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<WorkItem> WorkItems { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
