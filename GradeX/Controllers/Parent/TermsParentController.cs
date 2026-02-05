    using GradeX.Api.Controllers;
    using GradeX.Application.Features.TermsAndConditions.Query.GetAll;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Parent
{
    public class TermsParentController
        : BaseController
    {
        /// <summary>
        /// Get Terms & Conditions as HTML based on IP & Language
        /// </summary>
        /// <param name="lang">ar | en</param>


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetTerms(
        [FromQuery] string lang = "ar")
        {
            var ipAddress =
                HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                ?? HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _mediator.Send(new GetTermsQuery
            {
                Lang = lang,
                IpAddress = ipAddress
            });
            return Ok(result);
        }

    }
}
