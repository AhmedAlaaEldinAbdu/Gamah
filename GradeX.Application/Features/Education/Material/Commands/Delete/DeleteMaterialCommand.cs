

namespace GradeX.Application.Features.Materials.Commands.Delete
{
    public class DeleteMaterialCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
        public bool ForceDelete { get; set; } = false;
    }
}