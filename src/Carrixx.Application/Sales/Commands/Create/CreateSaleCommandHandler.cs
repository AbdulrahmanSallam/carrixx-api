using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Sales;
using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Carrixx.Application.Sales.Commands.Create;

public sealed class CreateSaleCommandHandler : BaseHandler, IRequestHandler<CreateSaleCommand, ErrorOr<Sale>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ISaleRepository _saleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<User> _userManager;

    public CreateSaleCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        ISaleRepository saleRepository,
        IUnitOfWork unitOfWork,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _saleRepository = saleRepository;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<ErrorOr<Sale>> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager() && !IsSalesPerson())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to create sales");

        var userIdResult = GetCurrentUserId();
        if (userIdResult.IsError)
            return userIdResult.Errors;

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        if (vehicle.Status != Domain.Enums.VehicleStatus.Available)
            return Error.Conflict("Vehicle.NotAvailable", "Vehicle is not available for sale");

        var customer = await _userManager.FindByIdAsync(request.CustomerId.ToString());
        if (customer is null)
            return Error.NotFound("Customer.NotFound", "Customer not found");

        var priceResult = Price.Create(request.SalePrice, request.Currency);
        if (priceResult.IsError)
            return priceResult.Errors;

        var saleResult = Sale.Create(
            request.VehicleId, userIdResult.Value, request.CustomerId,
            priceResult.Value, request.PaymentMethod, request.Notes);

        if (saleResult.IsError)
            return saleResult.Errors;

        var vehicleMarkResult = vehicle.MarkAsSold(saleResult.Value.Id, request.SalePrice, request.CustomerId);
        if (vehicleMarkResult.IsError)
            return vehicleMarkResult.Errors;

        _vehicleRepository.Update(vehicle);
        _saleRepository.Add(saleResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _saleRepository.GetByIdAsync(saleResult.Value.Id, cancellationToken) ?? saleResult.Value;
    }
}