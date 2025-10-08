using GradeX.Api.Controllers;
using GradeX.Application.Features.Education.AcademicSystem.Command.DeleteAcademicSystem;
using GradeX.Application.Features.Education.AcademicSystem.Queries.GetAcademicSystemById;
using GradeX.Application.Features.Education.AcademicSystem.Queries.GetAllAcademicSystems;
using GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.API.Controllers.Education
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicSystemController : BaseController
    {
        private readonly IMediator _mediator;

        public AcademicSystemController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 🟢 Get all academic systems with pagination and related data (Countries + SubSystems)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new GetAllAcademicSystemsQuery
            {
                PageIndex = pageNumber,
                PageSize = pageSize
            });


            return Ok(result);
        }

        /// <summary>
        /// 🟢 Get academic system by ID with Countries + SubSystems
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetAcademicSystemByIdQuery { Id = id });

            return Ok(result);
        }

        /// <summary>
        /// 🟢 Create new academic system
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAcademicSystemCommand command)
        {
            var result = await _mediator.Send(command);


            return Ok(result);
        }

        /// <summary>
        /// 🟢 Update existing academic system (replaces CountryIds & SubSystemIds)
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAcademicSystemCommand command)
        {
            var result = await _mediator.Send(command);

      

            return Ok(result);
        }

        /// <summary>
        /// 🔴 Delete academic system by ID
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteAcademicSystemCommand { Id = id });


            return Ok(result);
        }
    }
}
