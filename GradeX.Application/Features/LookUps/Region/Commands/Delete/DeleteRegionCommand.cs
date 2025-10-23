

namespace GradeX.Application.Features.Regions.Commands.Delete
{
    public class DeleteRegionCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }
}