
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;


namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetById
{
    public class GetApplicationsJobAdvertisementByIdQuery : IRequest<ResponseResult<ApplicationsJobAdvertisementDto>>
    {
        public Guid Id { get; set; }

        public GetApplicationsJobAdvertisementByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
