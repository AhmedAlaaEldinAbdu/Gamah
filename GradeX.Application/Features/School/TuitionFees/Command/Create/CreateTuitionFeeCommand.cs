
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create
{
    public class CreateTuitionFeeCommand : IRequest<ResponseResult<TuitionFeesDto>>
    {
        public CreateTuitionFeesRequest Request { get; set; }

        public CreateTuitionFeeCommand(CreateTuitionFeesRequest request)
        {
            Request = request;
        }
    }
}
