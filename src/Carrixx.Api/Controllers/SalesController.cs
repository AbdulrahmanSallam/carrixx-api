using Carrixx.Api.Mapping;
using Carrixx.Application.Sales.Commands.Create;
using Carrixx.Application.Sales.Queries.GetAll;
using Carrixx.Application.Sales.Queries.GetReport;
using Carrixx.Contracts.Common;
using Carrixx.Contracts.Sales;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

[Authorize]
public class SalesController : ApiController
{
    public SalesController(ISender mediator) : base(mediator) { }

    [Authorize(Roles = "Admin,Sales Manager,Sales Person")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleRequest request)
    {
        var command = new CreateSaleCommand(
            request.VehicleId,
            request.CustomerId,
            request.SalePrice,
            request.Currency,
            request.PaymentMethod,
            request.Notes);

        var result = await Mediator.Send(command);

        return result.Match(
            sale => Ok(sale.MapToResponse()),
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Sales Manager")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetAllSalesQuery(pageNumber, pageSize);
        var result = await Mediator.Send(query);

        return result.Match(
            sales =>
            {
                var totalCount = sales.Count;
                var response = sales.MapToPaginatedResponse(
                    totalCount, pageNumber, pageSize, s => s.MapToResponse());
                return Ok(response);
            },
            errors => Problem(errors));
    }

    [Authorize(Roles = "Admin,Sales Manager")]
    [HttpGet("report")]
    public async Task<IActionResult> GetReport()
    {
        var query = new GetSalesReportQuery();
        var result = await Mediator.Send(query);

        return result.Match(
            sales => Ok(new { sales = sales.Select(s => s.MapToResponse()), totalCount = sales.Count }),
            errors => Problem(errors));
    }
}