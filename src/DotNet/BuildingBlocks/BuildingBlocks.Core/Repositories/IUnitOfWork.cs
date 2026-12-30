using System.Threading;
using System.Threading.Tasks;

namespace BuildingBlocks.Core.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
