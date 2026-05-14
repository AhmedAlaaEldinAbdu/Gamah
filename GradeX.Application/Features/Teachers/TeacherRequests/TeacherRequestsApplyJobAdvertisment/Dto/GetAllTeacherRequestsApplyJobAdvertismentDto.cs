namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto
{
    public class GetAllTeacherRequestsApplyJobAdvertismentDto : PaginationResultDto
    {
        public List<TeacherRequestsApplyJobAdvertismentDto> TeacherRequestsApplyJobAdvertisments { get; set; } = new List<TeacherRequestsApplyJobAdvertismentDto>();
    }
}
