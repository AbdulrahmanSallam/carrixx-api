using Carrixx.Domain.Inquiries;

namespace Carrixx.Application.Common.Interfaces;

public interface IInquiryRepository
{
    Task<Inquiry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Inquiry>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);
    void Add(Inquiry inquiry);
    void Update(Inquiry inquiry);
}