using GradeX.Api.Controllers;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKCountries
{
    public class LKCountriesController : BaseController
    {
        [HttpGet("GetAllCountries")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCountries()
        {
            return Ok(await _mediator.Send(new GetAllLKCountriesQuery()));
        }
    }
}
