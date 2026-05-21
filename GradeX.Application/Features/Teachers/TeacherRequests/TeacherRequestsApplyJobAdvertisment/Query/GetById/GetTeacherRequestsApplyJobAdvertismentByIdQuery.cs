using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetById
{
    public class GetTeacherRequestsApplyJobAdvertismentByIdQuery 
        : IRequest<ResponseResult<GetTeacherRequestsApplyJobAdvertismentByIdDto>>
    {
        public GetTeacherRequestsApplyJobAdvertismentByIdQuery(Guid applicationJobAdvertismentId)
        {
            ApplicationJobAdvertismentId = applicationJobAdvertismentId;
        }

        public Guid ApplicationJobAdvertismentId { get; set; }
    }
}
