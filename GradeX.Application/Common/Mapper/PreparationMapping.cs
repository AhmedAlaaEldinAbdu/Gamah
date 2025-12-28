

using GradeX.Application.Features.School.Preparation.Dto;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void PreparationMapping()
        {
            CreateMap<CreatePreparationDto, Domain.Entities.School.Preparation>()
                .ForMember(dest => dest.SchoolBrancheId, opt => opt.MapFrom(src => src.SchoolBrancheId))
                .ForMember(dest => dest.BookId, opt => opt.MapFrom(src => src.BookId))
                .ForMember(dest => dest.LKSchoolStageId, opt => opt.MapFrom(src => src.LKSchoolStageId))
                .ForMember(dest => dest.Attachments, opt => opt.Ignore())
                .ForMember(dest => dest.PreparationClassRooms, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialId, opt => opt.MapFrom(src => src.MaterialId));
        }
    }
}
