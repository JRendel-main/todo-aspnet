
using System.ComponentModel;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TODO.APPLICATION.Dashboard.Models;
using Todo.API.Controllers;
using Queries = TODO.APPLICATION.Dashboard.Queries;
using System.Security.Claims;
using Todo.Application.Shared.Response;

namespace TODO.API.Controllers.Dashboard
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : BaseController
    {
        [HttpGet]
        [Description("Get the Dashboard Datas")]
        [ProducesResponseType(typeof(DashboardSummaryModel), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSummaryData()
        {
            var query = new Queries.Query();
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null)
            {
                query.UserId = Guid.Parse(userId);
            }
            else
            {
                var response = new BadRequestResponse("User not found!");
                return ResponseResult.HandleResponse<DashboardSummaryModel>(this, response);
            }

            var result = await Mediator.Send(query);
            return ResponseResult.HandleResponse<DashboardSummaryModel>(this, result);
        }
    }
}
