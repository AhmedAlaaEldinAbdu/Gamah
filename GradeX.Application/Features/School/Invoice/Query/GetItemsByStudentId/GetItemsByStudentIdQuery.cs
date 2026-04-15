
namespace GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId
{
    public class GetItemsByStudentIdQuery : IRequest<ResponseResult<GetItemsByStudentIdResponse>>
    {
        public GetItemsByStudentIdRequest Request { get; set; }

        public GetItemsByStudentIdQuery(GetItemsByStudentIdRequest request)
        {
            Request = request;
        }
    }
}
