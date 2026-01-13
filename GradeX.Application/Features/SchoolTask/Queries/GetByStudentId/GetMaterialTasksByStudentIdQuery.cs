

using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetByStudentId
{
    public class GetMaterialTasksByStudentIdQuery : IRequest<ResponseResult<GetMaterialTasksByStudentIdResponse>>
    {
        public GetMaterialTasksByStudentIdRequest Request { get; set; }

        public GetMaterialTasksByStudentIdQuery(GetMaterialTasksByStudentIdRequest request)
        {
            Request = request;
        }
    }
}
