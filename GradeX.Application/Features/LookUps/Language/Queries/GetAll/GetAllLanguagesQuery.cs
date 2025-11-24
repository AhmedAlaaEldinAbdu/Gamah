using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Queries.GetAll
{
    public class GetAllLanguagesQuery : IRequest<ResponseResult<GetAllLanguagesDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
