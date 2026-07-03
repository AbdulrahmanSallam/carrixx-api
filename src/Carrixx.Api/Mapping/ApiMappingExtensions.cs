using Carrixx.Contracts.Admin;
using Carrixx.Contracts.Authentication;
using Carrixx.Contracts.Brands;
using Carrixx.Contracts.Common;
using Carrixx.Contracts.Features;
using Carrixx.Contracts.Inquiries;
using Carrixx.Contracts.Models;
using Carrixx.Contracts.Sales;
using Carrixx.Contracts.Vehicles;
using Carrixx.Domain.Brands;
using Carrixx.Domain.Features;
using Carrixx.Domain.Inquiries;
using Carrixx.Domain.Models;
using Carrixx.Domain.Sales;
using Carrixx.Domain.Users;
using Carrixx.Domain.Vehicles;

namespace Carrixx.Api.Mapping;

public static class ApiMappingExtensions
{
    public static AuthResponse MapToAuthResponse(
        this User user,
        string accessToken,
        string refreshToken,
        DateTime accessTokenExpiration,
        DateTime refreshTokenExpiration)
    {
        return new AuthResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.Role.Name,
            accessToken,
            refreshToken,
            accessTokenExpiration,
            refreshTokenExpiration);
    }

    public static UserProfileResponse MapToProfileResponse(this User user)
    {
        return new UserProfileResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.Role.Name,
            user.IsActive,
            user.LastLoginAt,
            user.ProfilePictureUrl,
            user.CreatedAt);
    }

    public static VehicleResponse MapToResponse(this Vehicle vehicle)
    {
        return new VehicleResponse(
            vehicle.Id,
            vehicle.VIN,
            vehicle.BrandId,
            vehicle.Brand?.Name ?? string.Empty,
            vehicle.ModelId,
            vehicle.Model?.Name ?? string.Empty,
            vehicle.Year,
            vehicle.Price.Amount,
            vehicle.Price.Currency,
            vehicle.Mileage,
            vehicle.Color,
            vehicle.FuelType.Name,
            vehicle.Transmission.Name,
            vehicle.EngineSize,
            vehicle.Horsepower,
            vehicle.Doors,
            vehicle.Seats,
            vehicle.Description,
            vehicle.Status.Name,
            vehicle.IsFeatured,
            vehicle.ListedDate,
            vehicle.Images?.Select(i => i.MapToResponse()).ToList() ?? new(),
            vehicle.VehicleFeatures?.Select(vf => vf.MapToResponse()).ToList() ?? new(),
            vehicle.CreatedAt,
            vehicle.UpdatedAt);
    }

    public static VehicleListResponse MapToListResponse(this Vehicle vehicle)
    {
        return new VehicleListResponse(
            vehicle.Id,
            vehicle.VIN,
            vehicle.Brand?.Name ?? string.Empty,
            vehicle.Model?.Name ?? string.Empty,
            vehicle.Year,
            vehicle.Price.Amount,
            vehicle.Price.Currency,
            vehicle.Mileage,
            vehicle.Color,
            vehicle.FuelType.Name,
            vehicle.Transmission.Name,
            vehicle.Status.Name,
            vehicle.IsFeatured,
            vehicle.Images?.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                ?? vehicle.Images?.FirstOrDefault()?.ImageUrl,
            vehicle.ListedDate);
    }

    public static VehicleImageResponse MapToResponse(this VehicleImage image)
    {
        return new VehicleImageResponse(
            image.Id,
            image.ImageUrl,
            image.Caption,
            image.DisplayOrder,
            image.IsPrimary);
    }

    public static VehicleFeatureResponse MapToResponse(this VehicleFeature vehicleFeature)
    {
        return new VehicleFeatureResponse(
            vehicleFeature.FeatureId,
            vehicleFeature.Feature?.Name ?? string.Empty,
            vehicleFeature.Feature?.Category ?? string.Empty,
            vehicleFeature.AdditionalInfo);
    }

    public static BrandResponse MapToResponse(this Brand brand)
    {
        return new BrandResponse(
            brand.Id,
            brand.Name,
            brand.LogoUrl,
            brand.CountryOfOrigin,
            brand.Description,
            brand.IsActive,
            brand.Models?.Count ?? 0,
            brand.Vehicles?.Count ?? 0,
            brand.CreatedAt,
            brand.UpdatedAt);
    }

    public static BrandListResponse MapToListResponse(this Brand brand)
    {
        return new BrandListResponse(
            brand.Id,
            brand.Name,
            brand.LogoUrl,
            brand.CountryOfOrigin,
            brand.IsActive,
            brand.Models?.Count ?? 0);
    }

    public static ModelResponse MapToResponse(this Model model)
    {
        return new ModelResponse(
            model.Id,
            model.Name,
            model.Year,
            model.BrandId,
            model.Brand?.Name ?? string.Empty,
            model.BodyType,
            model.IsActive,
            model.Vehicles?.Count ?? 0,
            model.CreatedAt,
            model.UpdatedAt);
    }

    public static FeatureResponse MapToResponse(this Feature feature)
    {
        return new FeatureResponse(
            feature.Id,
            feature.Name,
            feature.Description,
            feature.Category,
            feature.IsActive,
            feature.VehicleFeatures?.Count ?? 0,
            feature.CreatedAt,
            feature.UpdatedAt);
    }

    public static SaleResponse MapToResponse(this Sale sale)
    {
        return new SaleResponse(
            sale.Id,
            sale.VehicleId,
            sale.Vehicle?.VIN ?? string.Empty,
            sale.Vehicle?.Brand?.Name ?? string.Empty,
            sale.Vehicle?.Model?.Name ?? string.Empty,
            sale.SalesPersonId,
            $"{sale.SalesPerson?.FirstName} {sale.SalesPerson?.LastName}",
            sale.CustomerId,
            $"{sale.Customer?.FirstName} {sale.Customer?.LastName}",
            sale.SalePrice.Amount,
            sale.SalePrice.Currency,
            sale.SaleDate,
            sale.PaymentMethod,
            sale.Notes,
            sale.CreatedAt);
    }

    public static InquiryResponse MapToResponse(this Inquiry inquiry)
    {
        return new InquiryResponse(
            inquiry.Id,
            inquiry.VehicleId,
            inquiry.Vehicle != null
                ? $"{inquiry.Vehicle.Year} {inquiry.Vehicle.Brand?.Name} {inquiry.Vehicle.Model?.Name}"
                : null,
            inquiry.CustomerId,
            inquiry.CustomerName,
            inquiry.ContactInfo.Email,
            inquiry.ContactInfo.PhoneNumber,
            inquiry.Message,
            inquiry.Status.Name,
            inquiry.Response,
            inquiry.RespondedAt,
            inquiry.CreatedAt);
    }

    public static InquiryListResponse MapToListResponse(this Inquiry inquiry)
    {
        return new InquiryListResponse(
            inquiry.Id,
            inquiry.CustomerName,
            inquiry.ContactInfo.Email,
            inquiry.Status.Name,
            inquiry.Vehicle != null
                ? $"{inquiry.Vehicle.Year} {inquiry.Vehicle.Brand?.Name} {inquiry.Vehicle.Model?.Name}"
                : null,
            inquiry.CreatedAt);
    }

    public static DashboardResponse MapToDashboardResponse(
        this Application.Admin.Queries.GetDashboard.DashboardData data)
    {
        return new DashboardResponse(
            data.TotalVehicles,
            data.AvailableVehicles,
            data.SoldVehicles,
            data.TotalSales,
            data.TotalRevenue,
            data.TotalInquiries,
            data.PendingInquiries,
            data.TotalUsers,
            new List<RecentActivityResponse>(),
            new Dictionary<string, int>(),
            new Dictionary<string, decimal>());
    }

    public static PaginatedResponse<TDestination> MapToPaginatedResponse<TSource, TDestination>(
        this List<TSource> items,
        int totalCount,
        int pageNumber,
        int pageSize,
        Func<TSource, TDestination> mapper)
    {
        var mappedItems = items.Select(mapper).ToList();
        return new PaginatedResponse<TDestination>(mappedItems, totalCount, pageNumber, pageSize);
    }
}