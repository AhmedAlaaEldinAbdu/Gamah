namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetAllTeacherDto : PaginationResultDto
    {
        public List<TeacherDto> Teachers { get; set; } = new List<TeacherDto>();
    }
}
