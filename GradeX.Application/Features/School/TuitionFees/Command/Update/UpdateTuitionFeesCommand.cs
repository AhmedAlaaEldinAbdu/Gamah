
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Update
{
    public class UpdateTuitionFeesCommand : IRequest<ResponseResult<TuitionFeesDto>>
    {
        public UpdateTuitionFeesCommand(Guid id, CreateTuitionFeesRequest request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public CreateTuitionFeesRequest Request { get; set; }
    }
}
