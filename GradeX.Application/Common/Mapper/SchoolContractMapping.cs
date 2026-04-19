using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void SchoolContractMapping()
        {
            CreateMap<CreateSchoolContractWithdrawalPeriodsDto, WithdrawalPeriod>().ReverseMap();

            CreateMap<CreateSchoolContractDto, SchoolContract>()
                .ForMember(dest => dest.SchoolBranchesId, opt => opt.MapFrom(src => src.SchoolBranchId))
                .ForMember(dest => dest.WithdrawalPeriods, opt => opt.MapFrom(src => src.WithdrawalPeriods))
                .ReverseMap();
        }
    }
}
