using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.LKAttachments;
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
        [HttpGet("GetAllCountriesMobile")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCountriesMobile([FromQuery] string lang = "ar")
        {
            return Ok(await _mediator.Send(new GetAllCountriesQuery { Language=lang}));
        }
        [HttpGet("GetAllCountriesWithLeave")]
        public async Task<IActionResult> GetAllCountriesWithLeave([FromQuery] GetAllCountriesWithLeaveQuery query)
        {
            return Ok(await _mediator.Send(query));
        }
        [HttpGet("GetLKAttachments")]
        [AllowAnonymous]
        public async Task<IActionResult> GetLKAttachments()
        {
            return Ok(await _mediator.Send(new GetLKAttachmentsCommand ()));
        }
    }
}
