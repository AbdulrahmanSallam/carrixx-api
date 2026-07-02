using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Sales;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Sales;

internal sealed class SaleRepository : ISaleRepository
{
    private readonly ApplicationDbContext _context;

    public SaleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Vehicle).ThenInclude(v => v.Brand)
            .Include(s => s.Vehicle).ThenInclude(v => v.Model)
            .Include(s => s.SalesPerson)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<List<Sale>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Vehicle).ThenInclude(v => v.Brand)
            .Include(s => s.Vehicle).ThenInclude(v => v.Model)
            .Include(s => s.SalesPerson)
            .Include(s => s.Customer)
            .OrderByDescending(s => s.SaleDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sales.CountAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sales.SumAsync(s => s.SalePrice.Amount, cancellationToken);
    }

    public async Task<Dictionary<string, decimal>> GetRevenueByMonthAsync(int months, CancellationToken cancellationToken = default)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months);
        return await _context.Sales
            .Where(s => s.SaleDate >= startDate)
            .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
            .Select(g => new { Month = $"{g.Key.Year}-{g.Key.Month:D2}", Revenue = g.Sum(s => s.SalePrice.Amount) })
            .ToDictionaryAsync(x => x.Month, x => x.Revenue, cancellationToken);
    }

    public void Add(Sale sale) => _context.Sales.Add(sale);
}