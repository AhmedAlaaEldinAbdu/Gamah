

using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAll
{
    public class GetAllTuitionFeesQuery : IRequest<ResponseResult<GetAllTuitionFeesDto>>
    {
        public GetAllTuitionFeesRequest Request { get; set; }

        public GetAllTuitionFeesQuery(GetAllTuitionFeesRequest request)
        {
            Request = request;
        }
    }
}
