using GradeX.Api.Controllers;
using GradeX.Application.Features.Materials.Commands.Create;
using GradeX.Application.Features.Materials.Commands.Delete;
using GradeX.Application.Features.Materials.Commands.Update;
using GradeX.Application.Features.Materials.Queries.GetAll;
using GradeX.Application.Features.Materials.Queries.GetById;
using GradeX.Application.Features.School.Offer.Command.Create;
using GradeX.Application.Features.School.Offer.Command.Delete;
using GradeX.Application.Features.School.Offer.Command.Update;
using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Application.Features.School.Offer.Queries.GetAll;
using GradeX.Application.Features.School.Offer.Queries.GetById;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
   
    public class OfferController : BaseController
    {
        /// <summary>
        /// ?? Get all  with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllOffersRequest Query)
        {
            var result = await _mediator.Send(new GetAllOffersQuery(Query));

            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetOfferByIdQuery(Id));
            return Ok(result);
        }

        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(Guid schoolBrancheId, [FromBody] List<CreateOfferRequest> dto)
        {
            var result = await _mediator.Send(new CreateOfferCommand(schoolBrancheId, dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Update 
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] UpdateOfferRequest dto)
        {
            var result = await _mediator.Send(new UpdateOfferCommand(Id , dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Delete  by ID
        /// </summary>
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeleteOfferCommand(Id));
            return Ok(result);
        }
    }
}
