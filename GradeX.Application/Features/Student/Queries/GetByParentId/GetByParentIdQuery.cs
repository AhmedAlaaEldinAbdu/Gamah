namespace GradeX.Application.Features.Student.Queries.GetByParentId
{
    public class GetByParentIdQuery : IRequest<ResponseResult<GetAllStudentDto>>
    {
        public Guid ParentId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";
    }
}
