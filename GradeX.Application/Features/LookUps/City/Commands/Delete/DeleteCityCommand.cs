

namespace GradeX.Application.Features.Citys.Commands.Delete
{
    public class DeleteCityCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }
}