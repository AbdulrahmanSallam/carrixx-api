using Carrixx.Domain.Models;

namespace Carrixx.Application.Common.Interfaces;

public interface IModelRepository
{
    Task<Model?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Model>> GetByBrandIdAsync(Guid brandId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, Guid brandId, CancellationToken cancellationToken = default);
    void Add(Model model);
    void Update(Model model);
}