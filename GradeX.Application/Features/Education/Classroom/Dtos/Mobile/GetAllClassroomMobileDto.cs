namespace GradeX.Application.Features.Education.Classroom.Dtos.Mobile
{
    public class GetAllClassroomMobileDto : PaginationResultDto
    {
        public List<ClassroomMobileDto> Classrooms { get; set; } = new List<ClassroomMobileDto>();
    }
}
