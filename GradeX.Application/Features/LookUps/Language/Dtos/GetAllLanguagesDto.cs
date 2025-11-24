namespace GradeX.Application.Features.LookUps.Language.Dtos
{
    public class GetAllLanguagesDto : PaginationResultDto
    {
        public List<LanguageDto> LanguageDto { get; set; } = new List<LanguageDto>();
    }
}
