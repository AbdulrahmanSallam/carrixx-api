using Carrixx.Api.Mapping;
using Carrixx.Application.Models.Commands.Create;
using Carrixx.Application.Models.Queries.GetByBrand;
using Carrixx.Contracts.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class ModelsController : ApiController
{
    public ModelsController(ISender mediator) : base(mediator) { }

    [HttpGet("brand/{brandId:guid}")]
    public async Task<IActionResult> GetByBrand(Guid brandId)
    {
        var query = new GetModelsByBrandQuery(brandId);
        var result = await Mediator.Send(query);

        return result.Match(
            models => Ok(models.Select(m => m.MapToResponse())),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModelRequest request)
    {
        var command = new CreateModelCommand(request.Name, request.Year, request.BrandId, request.BodyType);
        var result = await Mediator.Send(command);

        return result.Match(
            model => CreatedAtAction(
                nameof(GetByBrand),
                new { brandId = model.BrandId },
                model.MapToResponse()),
            errors => Problem(errors));
    }
}