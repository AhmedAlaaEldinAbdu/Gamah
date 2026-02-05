using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Dto;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Post
{
    public class ApplyForJobAdvertismentCommand : IRequest<TeacherResponseResult<bool>>
    {
        public ApplyForJobAdvertismentCommand(CreateApplyForJobAdvertismentDto dto)
        {
            Dto = dto;
        }

        public CreateApplyForJobAdvertismentDto Dto { get; set; }
    }
}
