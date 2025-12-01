

public class GetAllStudentDto : PaginationResultDto
{
    public List<StudentDto> StudentDto { get; set; } = new List<StudentDto>();

}

