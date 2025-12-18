

public class GetAllStudentApplicationDto : PaginationResultDto
{
    public List<StudentApplicationDto> StudentApplicationDto { get; set; } = new List<StudentApplicationDto>();

}

