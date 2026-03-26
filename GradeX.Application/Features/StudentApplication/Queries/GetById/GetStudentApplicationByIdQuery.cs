
namespace GradeX.Application.Features.StudentApplications.Queries.GetById
{
    public class GetStudentApplicationByIdQuery : IRequest<ResponseResult<StudentApplicationDto>>
    {
        public Guid Id { get; set; }
    }
}