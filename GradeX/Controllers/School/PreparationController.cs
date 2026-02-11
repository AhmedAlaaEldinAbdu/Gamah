using GradeX.Api.Controllers;
using GradeX.Application.Features.School.Preparation.Command.Create;
using GradeX.Application.Features.School.Preparation.Command.Delete;
using GradeX.Application.Features.School.Preparation.Command.Update;
using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetAll;
using GradeX.Application.Features.School.Preparation.Query.GetById;
using GradeX.Application.Features.School.Preparation.Query.GetByIdMobile;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    public class PreparationController : BaseController
    {
        /// <summary>
        /// ?? Get all  with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(Guid schoolBranchId , [FromQuery] GetAllPreparationsRequest Query)
        {
            var result = await _mediator.Send(new GetAllPreparationsQuery( Query ,schoolBranchId));

            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetPreparationByIdQuery(Id));
            return Ok(result);
        }
        /// <summary>
        /// ?? Get  by ID Mobile
        /// </summary>
        [HttpGet("mobile/{Id:guid}")]
        public async Task<IActionResult> GetByIdMobile(Guid Id)
        {
            var result = await _mediator.Send(new GetPreparationByIdMobileQuery(Id));
            return Ok(result);
        }
        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreatePreparationDto dto)
        {
            var result = await _mediator.Send(new CreatePreparationCommand(dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Update 
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromForm] CreatePreparationDto dto)
        {
            var result = await _mediator.Send(new UpdatePreparationCommand(Id, dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Delete  by ID
        /// </summary>
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeletePreparationCommand(Id));
            return Ok(result);
        }
    }
}
