using GradeX.Api.Controllers;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Queries;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKCountries
{
    [Route("api/[controller]")]
    [ApiController]
    public class LKCountriesController : BaseController
    {
        [HttpGet("GetAllCountries")]
        public async Task<IActionResult> GetAllCountries()
        {
            return Ok(await Mediator.Send(new GetAllLKCountriesQuery()));
        }
    }
}
