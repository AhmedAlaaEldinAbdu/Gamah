public class GetAllBookDto : PaginationResultDto
{
    public List<BookGradeDto> BookGradeDto { get; set; } = new List<BookGradeDto>();

}

