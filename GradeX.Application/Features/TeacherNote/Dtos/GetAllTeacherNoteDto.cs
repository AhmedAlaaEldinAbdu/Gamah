

public class GetAllTeacherNoteDto : PaginationResultDto
{
    public List<TeacherNoteDto> TeacherNoteDto { get; set; } = new List<TeacherNoteDto>();

}

