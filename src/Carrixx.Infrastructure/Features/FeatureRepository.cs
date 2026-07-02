using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Features;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Features;

internal sealed class FeatureRepository : IFeatureRepository
{
    private readonly ApplicationDbContext _context;

    public FeatureRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Feature?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Features.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<List<Feature>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _context.Features
            .Where(f => ids.Contains(f.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Feature>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Features
            .Include(f => f.VehicleFeatures)
            .OrderBy(f => f.Category)
            .ThenBy(f => f.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Features.AnyAsync(
            f => f.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public void Add(Feature feature) => _context.Features.Add(feature);
    public void Update(Feature feature) => _context.Features.Update(feature);
}