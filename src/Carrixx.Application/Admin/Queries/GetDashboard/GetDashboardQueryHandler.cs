using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Admin.Queries.GetDashboard;

public sealed class GetDashboardQueryHandler : BaseHandler, IRequestHandler<GetDashboardQuery, ErrorOr<DashboardData>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ISaleRepository _saleRepository;
    private readonly IInquiryRepository _inquiryRepository;

    public GetDashboardQueryHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        ISaleRepository saleRepository,
        IInquiryRepository inquiryRepository)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _saleRepository = saleRepository;
        _inquiryRepository = inquiryRepository;
    }

    public async Task<ErrorOr<DashboardData>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to view dashboard");

        var allVehicles = await _vehicleRepository.GetAllAsync(1, int.MaxValue, cancellationToken);
        var recentVehicles = await _vehicleRepository.GetAllAsync(1, 10, cancellationToken);
        var recentSales = await _saleRepository.GetAllAsync(1, 10, cancellationToken);
        var recentInquiries = await _inquiryRepository.GetAllAsync(1, 10, cancellationToken);

        return new DashboardData(
            TotalVehicles: allVehicles.Count,
            AvailableVehicles: allVehicles.Count(v => v.Status == Domain.Enums.VehicleStatus.Available),
            SoldVehicles: allVehicles.Count(v => v.Status == Domain.Enums.VehicleStatus.Sold),
            TotalSales: await _saleRepository.GetTotalCountAsync(cancellationToken),
            TotalRevenue: await _saleRepository.GetTotalRevenueAsync(cancellationToken),
            TotalInquiries: await _inquiryRepository.GetTotalCountAsync(cancellationToken),
            PendingInquiries: await _inquiryRepository.GetPendingCountAsync(cancellationToken),
            TotalUsers: allVehicles.Count,
            RecentVehicles: recentVehicles,
            RecentSales: recentSales,
            RecentInquiries: recentInquiries);
    }
}