using Carrixx.Domain.Inquiries;
using Carrixx.Domain.Sales;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Admin.Queries.GetDashboard;

public sealed record GetDashboardQuery : IRequest<ErrorOr<DashboardData>>;

public sealed record DashboardData(
    int TotalVehicles,
    int AvailableVehicles,
    int SoldVehicles,
    int TotalSales,
    decimal TotalRevenue,
    int TotalInquiries,
    int PendingInquiries,
    int TotalUsers,
    List<Vehicle> RecentVehicles,
    List<Sale> RecentSales,
    List<Inquiry> RecentInquiries);