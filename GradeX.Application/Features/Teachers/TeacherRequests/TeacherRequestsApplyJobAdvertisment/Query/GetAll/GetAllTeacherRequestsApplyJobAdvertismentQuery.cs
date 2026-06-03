using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetAll
{
    public class GetAllTeacherRequestsApplyJobAdvertismentQuery
        : IRequest<ResponseResult<GetAllTeacherRequestsApplyJobAdvertismentDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public ApplicationStatus? ApplicationStatus { get; set; }
        public string? TeacherName { get; set; }
        public Guid? JobAdvertismentId { get; set; }
        public WorkShedule? WorkShedule { get; set; }
        public Guid? QualificationId { get; set; }
        public int? YearsExperience { get; set; }
        public Guid? NationalityId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}