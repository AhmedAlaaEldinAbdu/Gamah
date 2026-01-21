
namespace GradeX.Application.Features.School.Preparation.Query.GetAll
{
    public class GetAllPreparationsQuery : IRequest<ResponseResult<GetAllPreparationsResponse>>
    {
        public Guid SchoolBranchId { get; set; }
        public GetAllPreparationsRequest Request {  get; set; }

        public GetAllPreparationsQuery(GetAllPreparationsRequest request, Guid schoolBranchId)
        {
            Request = request;
            SchoolBranchId = schoolBranchId;
        }
    }
}
