using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Command.Update
{
    public class UpdateJobAdvertismentCommand : IRequest<ResponseResult<JobAdvertismentDto>>
    {
        public Guid Id { get; set; }
        public CreateJobAdvertismentDto requestDto { get; set; }
    }
}
