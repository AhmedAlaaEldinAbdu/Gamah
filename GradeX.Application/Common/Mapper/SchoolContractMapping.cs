using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void SchoolContractMapping()
        {
            CreateMap<CreateSchoolContractWithdrawalPeriodsDto, WithdrawalPeriod>()
             .ForMember(dest => dest.Id, opt => opt.Ignore())
             .ForMember(dest => dest.SchoolContractId, opt => opt.Ignore())
             .ReverseMap();

            CreateMap<CreateSchoolContractDto, SchoolContract>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SchoolBranchesId, opt => opt.MapFrom(src => src.SchoolBranchId))
                .ForMember(dest => dest.WithdrawalPeriods, opt => opt.MapFrom(src => src.WithdrawalPeriods))
                .ForMember(dest => dest.RepresentativeDocument, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UpdateSchoolContractWithdrawalPeriodsDto, WithdrawalPeriod>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SchoolContractId, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UpdateSchoolContractDto, SchoolContract>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SchoolBranchesId, opt => opt.MapFrom(src => src.SchoolBranchId))
                .ForMember(dest => dest.WithdrawalPeriods, opt => opt.MapFrom(src => src.WithdrawalPeriods))
                .ForMember(dest => dest.RepresentativeDocument, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
