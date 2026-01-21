

namespace GradeX.Application.Features.School.Preparation.Command.Delete
{
    public class DeletePreparationCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeletePreparationCommand(Guid id)
        {
            Id = id;
        }
    }
}
