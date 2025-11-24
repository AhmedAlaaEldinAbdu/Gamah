using GradeX.Application.Features.LookUps.Language.Dtos;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LanguageMapping()
        {
            CreateMap<CreateLanguageDto, Domain.Entities.LookUps.LKLanguage>().ReverseMap();
        }
    }
}
