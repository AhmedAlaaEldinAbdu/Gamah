

using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetById
{
    public class GetTuitionFeesByIdQuery : IRequest<ResponseResult<TuitionFeesDto>>
    {
        public Guid Id {  get; set; }

        public GetTuitionFeesByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
