using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetById
{
    public class GetParentByIdQuery : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public string? Id { get; set; }
        public string Language { get; set; } = "ar";
    }

}
