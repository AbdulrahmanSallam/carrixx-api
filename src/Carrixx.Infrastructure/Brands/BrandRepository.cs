using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Brands;

internal sealed class BrandRepository : IBrandRepository
{
    private readonly ApplicationDbContext _context;

    public BrandRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Brand?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Brands.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Brand?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Brands
            .Include(b => b.Models)
            .Include(b => b.Vehicles)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<List<Brand>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Brands
            .Include(b => b.Models)
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Brands.AnyAsync(
            b => b.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public void Add(Brand brand) => _context.Brands.Add(brand);
    public void Update(Brand brand) => _context.Brands.Update(brand);
}