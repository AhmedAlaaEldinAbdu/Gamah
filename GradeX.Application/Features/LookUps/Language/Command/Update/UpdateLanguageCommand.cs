using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Features.LookUps.Language.Command.Update
{
    public class UpdateLanguageCommand : IRequest<ResponseResult<LanguageDto>>
    {
        public Guid Id {  get; set; }
        public CreateLanguageDto Dto { get; set; }
    }
}
