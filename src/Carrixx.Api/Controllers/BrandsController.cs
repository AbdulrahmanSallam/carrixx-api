using Carrixx.Api.Mapping;
using Carrixx.Application.Brands.Commands.Create;
using Carrixx.Application.Brands.Commands.ToggleStatus;
using Carrixx.Application.Brands.Commands.Update;
using Carrixx.Application.Brands.Queries.GetAll;
using Carrixx.Application.Brands.Queries.GetById;
using Carrixx.Contracts.Brands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class BrandsController : ApiController
{
    public BrandsController(ISender mediator) : base(mediator) { }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllBrandsQuery();
        var result = await Mediator.Send(query);

        return result.Match(
            brands => Ok(brands.Select(b => b.MapToListResponse())),
            errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetBrandByIdQuery(id);
        var result = await Mediator.Send(query);

        return result.Match(
            brand => Ok(brand.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBrandRequest request)
    {
        var command = new CreateBrandCommand(request.Name, request.LogoUrl, request.CountryOfOrigin, request.Description);
        var result = await Mediator.Send(command);

        return result.Match(
            brand => CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBrandRequest request)
    {
        var command = new UpdateBrandCommand(id, request.Name, request.LogoUrl, request.CountryOfOrigin, request.Description);
        var result = await Mediator.Send(command);

        return result.Match(
            brand => Ok(brand.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:guid}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var command = new ToggleBrandStatusCommand(id);
        var result = await Mediator.Send(command);

        return result.Match(
            brand => Ok(brand.MapToResponse()),
            errors => Problem(errors));
    }
}