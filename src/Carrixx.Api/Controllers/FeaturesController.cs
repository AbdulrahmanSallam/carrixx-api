using Carrixx.Api.Mapping;
using Carrixx.Application.Features.Commands.Create;
using Carrixx.Application.Features.Commands.Update;
using Carrixx.Application.Features.Queries.GetAll;
using Carrixx.Contracts.Features;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class FeaturesController : ApiController
{
    public FeaturesController(ISender mediator) : base(mediator) { }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllFeaturesQuery();
        var result = await Mediator.Send(query);

        return result.Match(
            features => Ok(features.Select(f => f.MapToResponse())),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFeatureRequest request)
    {
        var command = new CreateFeatureCommand(request.Name, request.Description, request.Category);
        var result = await Mediator.Send(command);

        return result.Match(
            feature => CreatedAtAction(
                nameof(GetAll),
                null,
                feature.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Inventory Manager")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFeatureRequest request)
    {
        var command = new UpdateFeatureCommand(id, request.Name, request.Description, request.Category);
        var result = await Mediator.Send(command);

        return result.Match(
            feature => Ok(feature.MapToResponse()),
            errors => Problem(errors));
    }
}