using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void SchoolContractMapping()
        {
            CreateMap<CreateSchoolContractDto, Domain.Entities.School.Contracts.SchoolContract>().ReverseMap();
        }
    }
}
