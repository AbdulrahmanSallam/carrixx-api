using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Inquiries;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Inquiries;

internal sealed class InquiryRepository : IInquiryRepository
{
    private readonly ApplicationDbContext _context;

    public InquiryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Inquiry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries
            .Include(i => i.Vehicle).ThenInclude(v => v!.Brand)
            .Include(i => i.Vehicle).ThenInclude(v => v!.Model)
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<List<Inquiry>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries
            .Include(i => i.Vehicle).ThenInclude(v => v!.Brand)
            .Include(i => i.Vehicle).ThenInclude(v => v!.Model)
            .OrderByDescending(i => i.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries.CountAsync(cancellationToken);
    }

    public async Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Inquiries
            .CountAsync(i => i.Status == InquiryStatus.New, cancellationToken);
    }

    public void Add(Inquiry inquiry) => _context.Inquiries.Add(inquiry);
    public void Update(Inquiry inquiry) => _context.Inquiries.Update(inquiry);
}