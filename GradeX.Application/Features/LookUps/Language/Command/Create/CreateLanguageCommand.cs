using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Command.Create
{
    public class CreateLanguageCommand : IRequest<ResponseResult<LanguageDto>>
    {
        public CreateLanguageDto Dto { get; set; }
    }
}
