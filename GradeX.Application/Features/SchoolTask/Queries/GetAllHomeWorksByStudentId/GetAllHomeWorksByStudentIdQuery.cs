

namespace GradeX.Application.Features.SchoolTask.Queries.GetAllHomeWorksByStudentId
{
    public class GetAllHomeWorksByStudentIdQuery : IRequest<ResponseResult<GetAllHomeWorksByStudentIdResponse>>
    {
        public GetAllHomeWorksByStudentIdQuery(Guid studentId, GetAllHomeWorksByStudentIdRequest request)
        {
            StudentId = studentId;
            Request = request;
        }

        public Guid StudentId { get; set; }
        public GetAllHomeWorksByStudentIdRequest Request { get; set; }
    }
}
