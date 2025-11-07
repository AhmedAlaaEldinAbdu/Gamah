using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetById
{
    public class GetParentByIdQuery : IRequest<Ardalis.Result.Result<GetParentByIdDto>>
    {
        public string Id { get; set; }
    }

}
