using MedManager.Domain.Entities;

namespace MedManager.Application.Abstractions.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        Task AddAsync(Category category, CancellationToken cancellationToken = default);

        void Update(Category category);

        void Delete(Category category);
    }
}
