using MedManager.Application.Abstractions.Repositories;

namespace MedManager.Infrastructure.Persistence
{
    public class UnitOfWork(MedManagerDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
    }
}
