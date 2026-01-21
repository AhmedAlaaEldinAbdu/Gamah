using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Create
{
    public class CreateJobAdvertismentCommand : IRequest<ResponseResult<JobAdvertismentDto>>
    {
        public CreateJobAdvertismentDto CreateJobAdvertismentDto { get; set; }
    }
}
