
namespace GradeX.Application.Features.Education.Book.Queries.GetAllByGradeId
{
    public class GetAllBooksByGradeIdRequest
    {
        public Guid GradeId {  get; set; }
        public Guid? ClassroomId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
