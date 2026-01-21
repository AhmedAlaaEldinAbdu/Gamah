

public class GetAllTeacherAssignmentDto : PaginationResultDto
{
    public List<TeacherAssignmentDto> TeacherAssignmentDto { get; set; } = new List<TeacherAssignmentDto>();

}

