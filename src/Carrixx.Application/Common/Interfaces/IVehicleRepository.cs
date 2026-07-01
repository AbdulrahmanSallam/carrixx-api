using Carrixx.Domain.Vehicles;

namespace Carrixx.Application.Common.Interfaces;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Vehicle>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<List<Vehicle>> SearchAsync(string? searchTerm, Guid? brandId, Guid? modelId,
        decimal? minPrice, decimal? maxPrice, int? minYear, int? maxYear,
        string? fuelType, string? transmission, string? status,
        string? sortBy, bool sortDescending, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetSearchCountAsync(string? searchTerm, Guid? brandId, Guid? modelId,
        decimal? minPrice, decimal? maxPrice, int? minYear, int? maxYear,
        string? fuelType, string? transmission, string? status,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByVinAsync(string vin, CancellationToken cancellationToken = default);
    void Add(Vehicle vehicle);
    void Update(Vehicle vehicle);
    void Remove(Vehicle vehicle);
}