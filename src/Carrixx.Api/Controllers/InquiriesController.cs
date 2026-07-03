using Carrixx.Api.Mapping;
using Carrixx.Application.Inquiries.Commands.Create;
using Carrixx.Application.Inquiries.Commands.Respond;
using Carrixx.Application.Inquiries.Queries.GetAll;
using Carrixx.Contracts.Inquiries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class InquiriesController : ApiController
{
    public InquiriesController(ISender mediator) : base(mediator) { }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInquiryRequest request)
    {
        var command = new CreateInquiryCommand(
            request.VehicleId,
            request.CustomerName,
            request.Email,
            request.PhoneNumber,
            request.Message);

        var result = await Mediator.Send(command);

        return result.Match(
            inquiry => Ok(inquiry.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Sales Manager,Sales Person")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetAllInquiriesQuery(pageNumber, pageSize);
        var result = await Mediator.Send(query);

        return result.Match(
            inquiries =>
            {
                var totalCount = inquiries.Count;
                var response = inquiries.MapToPaginatedResponse(
                    totalCount, pageNumber, pageSize, i => i.MapToListResponse());
                return Ok(response);
            },
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Sales Manager,Sales Person")]
    [HttpPost("{id:guid}/respond")]
    public async Task<IActionResult> Respond(Guid id, [FromBody] RespondToInquiryRequest request)
    {
        var command = new RespondToInquiryCommand(id, request.Response);
        var result = await Mediator.Send(command);

        return result.Match(
            inquiry => Ok(inquiry.MapToResponse()),
            errors => Problem(errors));
    }
}