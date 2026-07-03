using Carrixx.Api.Mapping;
using Carrixx.Application.Admin.Queries.GetDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

[Authorize(Roles = "Admin,Sales Manager")]
public class AdminController : ApiController
{
    public AdminController(ISender mediator) : base(mediator) { }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var query = new GetDashboardQuery();
        var result = await Mediator.Send(query);

        return result.Match(
            data => Ok(data.MapToDashboardResponse()),
            errors => Problem(errors));
    }
}