using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Models;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Models;

internal sealed class ModelRepository : IModelRepository
{
    private readonly ApplicationDbContext _context;

    public ModelRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Model?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Models.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<List<Model>> GetByBrandIdAsync(Guid brandId, CancellationToken cancellationToken = default)
    {
        return await _context.Models
            .Include(m => m.Brand)
            .Where(m => m.BrandId == brandId)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, Guid brandId, CancellationToken cancellationToken = default)
    {
        return await _context.Models.AnyAsync(
            m => m.Id == id && m.BrandId == brandId, cancellationToken);
    }

    public void Add(Model model) => _context.Models.Add(model);
    public void Update(Model model) => _context.Models.Update(model);
}