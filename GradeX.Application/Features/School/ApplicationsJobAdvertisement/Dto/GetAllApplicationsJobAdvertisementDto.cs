

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class GetAllApplicationsJobAdvertisementDto : PaginationResultDto
    {
       public  List<ApplicationsJobAdvertisementDto> ApplicationsJobAdvertisementDtos { get; set; } = new List<ApplicationsJobAdvertisementDto>();
    }
}
