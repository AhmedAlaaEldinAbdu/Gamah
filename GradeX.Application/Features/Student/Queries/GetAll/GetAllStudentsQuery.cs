
namespace GradeX.Application.Features.Students.Queries.GetAll
{
    public class GetAllStudentsQuery : IRequest<ResponseResult<GetAllStudentDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";
        public Guid? GradeId { get; set; }
        public Guid? ClassroomId { get; set; }
        public Guid? Createby { get; set; }
        public DateTime? Date { get; set; }
        public string? StudentName { get; set; }

    }
}