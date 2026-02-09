

public class GetAllTeacherMessageDto : PaginationResultDto
{
    public List<TeacherMessageDto> TeacherMessageDto { get; set; } = new List<TeacherMessageDto>();

}

