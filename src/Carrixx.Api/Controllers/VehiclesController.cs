using Carrixx.Api.Mapping;
using Carrixx.Application.Vehicles.Commands.AddImage;
using Carrixx.Application.Vehicles.Commands.Create;
using Carrixx.Application.Vehicles.Commands.Delete;
using Carrixx.Application.Vehicles.Commands.SetPrimaryImage;
using Carrixx.Application.Vehicles.Commands.ToggleFeatured;
using Carrixx.Application.Vehicles.Commands.Update;
using Carrixx.Application.Vehicles.Commands.UpdateStatus;
using Carrixx.Application.Vehicles.Queries.GetAll;
using Carrixx.Application.Vehicles.Queries.GetById;
using Carrixx.Application.Vehicles.Queries.Search;
using Carrixx.Contracts.Common;
using Carrixx.Contracts.Vehicles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class VehiclesController : ApiController
{
    public VehiclesController(ISender mediator) : base(mediator) { }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetAllVehiclesQuery(pageNumber, pageSize);
        var result = await Mediator.Send(query);

        return result.Match(
            vehicles =>
            {
                var totalCount = vehicles.Count;
                var response = vehicles.MapToPaginatedResponse(
                    totalCount, pageNumber, pageSize, v => v.MapToListResponse());
                return Ok(response);
            },
            errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetVehicleByIdQuery(id);
        var result = await Mediator.Send(query);

        return result.Match(
            vehicle => Ok(vehicle.MapToResponse()),
            errors => Problem(errors));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] VehicleSearchRequest request)
    {
        var query = new SearchVehiclesQuery(
            request.SearchTerm,
            request.BrandId,
            request.ModelId,
            request.MinPrice,
            request.MaxPrice,
            request.MinYear,
            request.MaxYear,
            request.FuelType,
            request.Transmission,
            request.Status,
            request.SortBy,
            request.SortDescending,
            request.PageNumber,
            request.PageSize);

        var result = await Mediator.Send(query);

        return result.Match(
            vehicles =>
            {
                var totalCount = vehicles.Count;
                var response = vehicles.MapToPaginatedResponse(
                    totalCount, request.PageNumber, request.PageSize, v => v.MapToListResponse());
                return Ok(response);
            },
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleRequest request)
    {
        var command = new CreateVehicleCommand(
            request.VIN,
            request.BrandId,
            request.ModelId,
            request.Year,
            request.Price,
            request.Currency,
            request.Mileage,
            request.Color,
            request.FuelType,
            request.Transmission,
            request.EngineSize,
            request.Horsepower,
            request.Doors,
            request.Seats,
            request.Description,
            request.FeatureIds);

        var result = await Mediator.Send(command);

        return result.Match(
            vehicle => CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVehicleRequest request)
    {
        var command = new UpdateVehicleCommand(id, request.Price, request.Currency, request.Mileage, request.Color, request.Description);
        var result = await Mediator.Send(command);

        return result.Match(
            vehicle => Ok(vehicle.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager,Sales Manager")]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateVehicleStatusRequest request)
    {
        var command = new UpdateVehicleStatusCommand(id, request.Status);
        var result = await Mediator.Send(command);

        return result.Match(
            vehicle => Ok(vehicle.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteVehicleCommand(id);
        var result = await Mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPost("{id:guid}/images")]
    public async Task<IActionResult> AddImage(Guid id, [FromBody] AddImageRequest request)
    {
        var command = new AddVehicleImageCommand(id, request.ImageUrl, request.Caption, request.DisplayOrder, request.IsPrimary);
        var result = await Mediator.Send(command);

        return result.Match(
            image => Ok(image.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPatch("{vehicleId:guid}/images/{imageId:guid}/primary")]
    public async Task<IActionResult> SetPrimaryImage(Guid vehicleId, Guid imageId)
    {
        var command = new SetPrimaryImageCommand(vehicleId, imageId);
        var result = await Mediator.Send(command);

        return result.Match(
            image => Ok(image.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Sales Manager")]
    [HttpPatch("{id:guid}/featured")]
    public async Task<IActionResult> ToggleFeatured(Guid id)
    {
        var command = new ToggleFeaturedCommand(id);
        var result = await Mediator.Send(command);

        return result.Match(
            vehicle => Ok(vehicle.MapToResponse()),
            errors => Problem(errors));
    }
}

public sealed record AddImageRequest(
    string ImageUrl,
    string? Caption,
    int DisplayOrder,
    bool IsPrimary);