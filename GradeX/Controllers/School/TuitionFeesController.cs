

using GradeX.Api.Controllers;
using GradeX.Application.Features.School.TuitionFees.Command.Create;
using GradeX.Application.Features.School.TuitionFees.Command.Delete;
using GradeX.Application.Features.School.TuitionFees.Command.Update;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.CalculationTuitionFees;
using GradeX.Application.Features.School.TuitionFees.Queries.GetAll;
using GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment;
using GradeX.Application.Features.School.TuitionFees.Queries.GetByGradeId;
using GradeX.Application.Features.School.TuitionFees.Queries.GetById;
using GradeX.Application.Features.School.TuitionFees.Queries.GetGradesWithTuitionFeesByBranchId;
using GradeX.Application.Features.School.TuitionFees.Queries.GetInstallmentPlanByInstallmentId;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{

    public class TuitionFeesController : BaseController
    {
        /// <summary>
        /// ?? Get all  with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllTuitionFeesRequest Query)
        {
            var result = await _mediator.Send(new GetAllTuitionFeesQuery(Query));

            return Ok(result);
        }

        [HttpGet("CalculationTuitionFees")]
        public async Task<IActionResult> CalculationTuitionFees([FromQuery] CalculationTuitionFeesQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetTuitionFeesByIdQuery(Id));
            return Ok(result);
        }
        /// <summary>
        /// ?? Get  by GradeId
        /// </summary>
        [HttpGet("{gradId:guid}/{schoolBrancheId:guid}")]
        public async Task<IActionResult> GetTuitionFeesByGradeId(Guid gradId , Guid schoolBrancheId, [FromQuery] string? search = "")
        {
            var result = await _mediator.Send(new GetTuitionFeesByGradeIdQuery() {GradeId = gradId , SchoolBrancheId = schoolBrancheId, search = search});
            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by School branch Id (Grades with Fees)
        /// </summary>
        [HttpGet("{schoolBrancheId:guid}/grades-fees")]
        public async Task<IActionResult> GetGradesWithFess(Guid schoolBrancheId, [FromQuery] string? search = "")
        {
            var result = await _mediator.Send(new GetGradesWithTuitionFeesByBranchIdQuery(new GetGradesWithTuitionFeesByBranchIdRequest() {SchoolBrancheId = schoolBrancheId , Search = search}));

            return Ok(result);
        }


        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTuitionFeesRequest dto)
        {
            var result = await _mediator.Send(new CreateTuitionFeeCommand(dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Update 
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateTuitionFeesRequest dto)
        {
            var result = await _mediator.Send(new UpdateTuitionFeesCommand(Id, dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Delete  by ID
        /// </summary>
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeleteTuitionFeesCommand(Id));
            return Ok(result);
        }

        /// <summary>
        /// ?? GetAllInstallment  
        /// </summary>
        [HttpGet("GetAllInstallments")]
        public async Task<IActionResult> GetAllInstallment(Guid schoolBranchId,[FromQuery] GetAllInstallmentRequest dto)
        {
            var result = await _mediator.Send(new GetAllInstallmentQuery(dto , schoolBranchId));
            return Ok(result);
        }


        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("InstallmentPlanByInstallmentId{installmentId:guid}")]
        public async Task<IActionResult> InstallmentPlanByInstallmentId(Guid installmentId)
        {
            var result = await _mediator.Send(new GetInstallmentPlanByInstallmentIdQuery(installmentId));
            return Ok(result);
        }
    }
}
