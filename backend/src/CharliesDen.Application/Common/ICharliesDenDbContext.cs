using CharliesDen.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CharliesDen.Application.Common;

/// <summary>
/// The slice of the database the Application layer is allowed to use.
/// Infrastructure's CharliesDenDbContext implements it; services depend on this
/// interface, so they can be tested without SQL Server.
/// </summary>
public interface ICharliesDenDbContext
{
    DbSet<Category> Categories { get; }
    DbSet<Plant> Plants { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
