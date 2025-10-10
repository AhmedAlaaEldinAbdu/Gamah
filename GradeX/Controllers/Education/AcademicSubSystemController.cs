using GradeX.Api.Controllers;
using GradeX.Application.Features.Education.AcademicSubSystem.Commands.CreateAcademicSubSystem;
using GradeX.Application.Features.Education.AcademicSubSystem.Commands.DeleteAcademicSubSystem;
using GradeX.Application.Features.Education.AcademicSubSystem.Commands.UpdateAcademicSubSystem;
using GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcademicSubSystemById;
using GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAllAcademicSubSystems;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.API.Controllers.Education
{
    public class AcademicSubSystemController : BaseController
    {
        /// <summary>
        /// 🔹 Get all AcademicSubSystems with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new GetAllAcademicSubSystemsQuery
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            });

            return Ok(result);
        }

        /// <summary>
        /// 🔹 Get AcademicSubSystem by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetAcademicSubSystemByIdQuery { Id = id });
            return Ok(result);
        }

        /// <summary>
        /// 🔹 Create new AcademicSubSystem
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAcademicSubSystemCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// 🔹 Update existing AcademicSubSystem
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAcademicSubSystemCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// 🔹 Delete AcademicSubSystem by ID
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteAcademicSubSystemCommand { Id = id });
            return Ok(result);
        }
    }
}
