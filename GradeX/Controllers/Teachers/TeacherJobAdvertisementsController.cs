using GradeX.Api.Controllers;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Delete;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Post;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Dto;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById;
using GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Delete;
using GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Command.Post;
using GradeX.Application.Features.Teachers.JobAdvertisement.FavoriteJobAdvertisement.Dto;
using GradeX.Application.Features.Teachers.JobAdvertisement.Query.GetAllJobAdvertismentByDistance;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Teachers
{
    public class TeacherJobAdvertisementsController : BaseController
    {
        [HttpGet("GetAllJobAdvertismentByDistance")]
        public async Task<IActionResult> GetAllJobAdvertismentByDistance([FromQuery] GetAllJobAdvertismentByDistanceQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpPost("FavoriteJobAdvertisement")]
        public async Task<IActionResult> FavoriteJobAdvertisement(CreateFavoriteJobAdvertisementDto dto)
        {
            var result = await _mediator.Send(new PostFavoriteJobAdvertisementCommand { request = dto });
            return Ok(result);
        }

        [HttpDelete("FavoriteJobAdvertisement")]
        public async Task<IActionResult> FavoriteJobAdvertisement([FromForm] DeleteFavoriteJobAdvertisementCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("ApplyForJob")]
        public async Task<IActionResult> ApplyForJob([FromForm] CreateApplyForJobAdvertismentDto dto)
        {
            var result = await _mediator.Send(new ApplyForJobAdvertismentCommand(dto));
            return Ok(result);
        }

        [HttpDelete("MyApplicationJob/{applicationJobId}")]
        public async Task<IActionResult> MyApplicationJob(Guid applicationJobId)
        {
            var result = await _mediator.Send(
                new DeleteApplyForJobAdvertismentCommand(applicationJobId)
            );

            return Ok(result);
        }


        [HttpGet("GetAllMyApplicationJob")]
        public async Task<IActionResult> GetAllMyApplicationJob([FromQuery] GetMyApplicationJobQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpGet("GetMyApplicationJobById/{applicationJobId}")]
        public async Task<IActionResult> GetMyApplicationJobById(Guid applicationJobId)
        {
            var result = await _mediator.Send(
                new GetMyApplicationJobByIdQuery(applicationJobId)
            );

            return Ok(result);
        }
    }
}
