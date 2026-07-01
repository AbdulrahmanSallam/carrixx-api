namespace Carrixx.Contracts.Admin;

public sealed record DashboardResponse(
    int TotalVehicles,
    int AvailableVehicles,
    int SoldVehicles,
    int TotalSales,
    decimal TotalRevenue,
    int TotalInquiries,
    int PendingInquiries,
    int TotalUsers,
    List<RecentActivityResponse> RecentActivities,
    Dictionary<string, int> VehiclesByBrand,
    Dictionary<string, decimal> RevenueByMonth);

public sealed record RecentActivityResponse(
    string ActivityType,
    string Description,
    DateTime Timestamp,
    Guid? RelatedEntityId);