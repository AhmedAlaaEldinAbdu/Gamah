

namespace GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId
{
    public class GetItemsByStudentIdResponse : PaginationResultDto
    {
        public List<GetItemsByStudentIdDto> Items { get; set; } = new List<GetItemsByStudentIdDto>();

    }
}
