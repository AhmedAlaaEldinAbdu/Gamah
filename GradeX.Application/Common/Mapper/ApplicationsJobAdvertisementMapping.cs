

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void ApplicationsJobAdvertisementMapping()
        {
            CreateMap<CreateApplicationsJobAdvertisementDto, Domain.Entities.School.ApplicationsJobAdvertisement>();
        }
    }
}
