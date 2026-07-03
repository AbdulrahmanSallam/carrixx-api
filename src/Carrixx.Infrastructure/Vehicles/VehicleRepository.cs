using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Vehicles;
using Carrixx.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Carrixx.Infrastructure.Vehicles;

internal sealed class VehicleRepository : IVehicleRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<Vehicle?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .Include(v => v.Images.OrderBy(i => i.DisplayOrder))
            .Include(v => v.VehicleFeatures)
                .ThenInclude(vf => vf.Feature)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<List<Vehicle>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .Include(v => v.Images)
            .OrderByDescending(v => v.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Vehicle>> SearchAsync(
        string? searchTerm, Guid? brandId, Guid? modelId,
        decimal? minPrice, decimal? maxPrice, int? minYear, int? maxYear,
        string? fuelType, string? transmission, string? status,
        string? sortBy, bool sortDescending, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Vehicles
            .Include(v => v.Brand)
            .Include(v => v.Model)
            .Include(v => v.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(v =>
                v.VIN.Contains(searchTerm) ||
                v.Brand.Name.Contains(searchTerm) ||
                v.Model.Name.Contains(searchTerm) ||
                (v.Description != null && v.Description.Contains(searchTerm)));
        }

        if (brandId.HasValue)
            query = query.Where(v => v.BrandId == brandId.Value);

        if (modelId.HasValue)
            query = query.Where(v => v.ModelId == modelId.Value);

        if (minPrice.HasValue)
            query = query.Where(v => v.Price.Amount >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(v => v.Price.Amount <= maxPrice.Value);

        if (minYear.HasValue)
            query = query.Where(v => v.Year >= minYear.Value);

        if (maxYear.HasValue)
            query = query.Where(v => v.Year <= maxYear.Value);

        // Fix: Convert string to SmartEnum before querying
        if (!string.IsNullOrWhiteSpace(fuelType) && FuelType.TryFromName(fuelType, out var ft))
            query = query.Where(v => v.FuelType == ft);

        if (!string.IsNullOrWhiteSpace(transmission) && TransmissionType.TryFromName(transmission, out var tr))
            query = query.Where(v => v.Transmission == tr);

        if (!string.IsNullOrWhiteSpace(status) && VehicleStatus.TryFromName(status, out var st))
            query = query.Where(v => v.Status == st);

        query = sortBy?.ToLower() switch
        {
            "price" => sortDescending
                ? query.OrderByDescending(v => v.Price.Amount)
                : query.OrderBy(v => v.Price.Amount),
            "year" => sortDescending
                ? query.OrderByDescending(v => v.Year)
                : query.OrderBy(v => v.Year),
            "mileage" => sortDescending
                ? query.OrderByDescending(v => v.Mileage)
                : query.OrderBy(v => v.Mileage),
            _ => sortDescending
                ? query.OrderByDescending(v => v.CreatedAt)
                : query.OrderBy(v => v.CreatedAt)
        };

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles.CountAsync(cancellationToken);
    }

    public async Task<int> GetSearchCountAsync(
        string? searchTerm, Guid? brandId, Guid? modelId,
        decimal? minPrice, decimal? maxPrice, int? minYear, int? maxYear,
        string? fuelType, string? transmission, string? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Vehicles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(v =>
                v.VIN.Contains(searchTerm) ||
                v.Brand.Name.Contains(searchTerm) ||
                v.Model.Name.Contains(searchTerm));
        }

        if (brandId.HasValue) query = query.Where(v => v.BrandId == brandId.Value);
        if (modelId.HasValue) query = query.Where(v => v.ModelId == modelId.Value);
        if (minPrice.HasValue) query = query.Where(v => v.Price.Amount >= minPrice.Value);
        if (maxPrice.HasValue) query = query.Where(v => v.Price.Amount <= maxPrice.Value);
        if (minYear.HasValue) query = query.Where(v => v.Year >= minYear.Value);
        if (maxYear.HasValue) query = query.Where(v => v.Year <= maxYear.Value);

        if (!string.IsNullOrWhiteSpace(fuelType) && FuelType.TryFromName(fuelType, out var ft))
            query = query.Where(v => v.FuelType == ft);

        if (!string.IsNullOrWhiteSpace(transmission) && TransmissionType.TryFromName(transmission, out var tr))
            query = query.Where(v => v.Transmission == tr);

        if (!string.IsNullOrWhiteSpace(status) && VehicleStatus.TryFromName(status, out var st))
            query = query.Where(v => v.Status == st);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<bool> ExistsByVinAsync(string vin, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles.AnyAsync(v => v.VIN == vin, cancellationToken);
    }

    public void Add(Vehicle vehicle) => _context.Vehicles.Add(vehicle);
    public void Update(Vehicle vehicle) => _context.Vehicles.Update(vehicle);
    public void Remove(Vehicle vehicle) => _context.Vehicles.Remove(vehicle);
}