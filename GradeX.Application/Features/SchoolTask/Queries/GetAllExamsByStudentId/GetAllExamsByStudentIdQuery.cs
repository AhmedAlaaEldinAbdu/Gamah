namespace GradeX.Application.Features.SchoolTask.Queries.GetAllExamsByStudentId
{
    public class GetAllExamsByStudentIdQuery : IRequest<ResponseResult<GetAllExamsByStudentIdResponse>>
    {
        public GetAllExamsByStudentIdQuery(Guid studentId, GetAllExamsByStudentIdRequest request)
        {
            StudentId = studentId;
            Request = request;
        }

        public Guid StudentId {  get; set; }
        public GetAllExamsByStudentIdRequest Request { get; set;}

       
    }
}
