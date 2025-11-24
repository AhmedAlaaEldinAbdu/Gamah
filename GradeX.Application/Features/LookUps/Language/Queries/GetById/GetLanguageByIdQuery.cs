using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Queries.GetById
{
    public class GetLanguageByIdQuery : IRequest<ResponseResult<LanguageDto>>
    {
        public Guid Id { get; set; }
    }
}
