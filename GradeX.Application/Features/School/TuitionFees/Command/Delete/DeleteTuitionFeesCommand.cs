
namespace GradeX.Application.Features.School.TuitionFees.Command.Delete
{
    public class DeleteTuitionFeesCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeleteTuitionFeesCommand(Guid id)
        {
            Id = id;
        }
    }
}
