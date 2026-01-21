using GradeX.Application.Features.School.JobAdvertisment.Dto;

namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetById
{
    public class GetJobAdvertismentByIdQuery : IRequest<ResponseResult<JobAdvertismentDto>>
    {
        public Guid Id { get; set; }
    }
}
