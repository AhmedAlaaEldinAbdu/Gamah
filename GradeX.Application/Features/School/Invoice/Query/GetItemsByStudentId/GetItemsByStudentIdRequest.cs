

namespace GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId
{
    public class GetItemsByStudentIdRequest
    {
        public Guid StudentId { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
}
