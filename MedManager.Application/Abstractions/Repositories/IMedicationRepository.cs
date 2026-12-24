using MedManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedManager.Application.Abstractions.Repositories
{
    public interface IMedicationRepository
    {
        Task<Medication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Medication>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Medication?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Medication>> GetAllByActiveIngAsync(string activeIngredient, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Medication>> GetAllByCategoryAsync(string categoryName, CancellationToken cancellationToken = default);

        Task AddAsync(Medication medication, CancellationToken cancellationToken = default);

        void Update(Medication medication);

        void Delete(Medication medication);
    }
}
