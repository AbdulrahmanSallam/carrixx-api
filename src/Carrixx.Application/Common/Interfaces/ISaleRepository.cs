using Carrixx.Domain.Sales;

namespace Carrixx.Application.Common.Interfaces;

public interface ISaleRepository
{
    Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Sale>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<string, decimal>> GetRevenueByMonthAsync(int months, CancellationToken cancellationToken = default);
    void Add(Sale sale);
}