
using Carrixx.Domain.Features;

namespace Carrixx.Application.Common.Interfaces;

public interface IFeatureRepository
{
    Task<Feature?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Feature>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default);
    Task<List<Feature>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    void Add(Feature feature);
    void Update(Feature feature);
}