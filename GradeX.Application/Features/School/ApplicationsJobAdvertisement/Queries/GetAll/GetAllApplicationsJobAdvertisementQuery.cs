
using GradeX.Application.Common.Response;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetAll
{
    public class GetAllApplicationsJobAdvertisementQuery : IRequest<ResponseResult<GetAllApplicationsJobAdvertisementDto>>
    {
        public GetAllApplicationsJobRequest Request { get; set; }

        public GetAllApplicationsJobAdvertisementQuery(GetAllApplicationsJobRequest request)
        {
            Request = request;
        }
    }
}
