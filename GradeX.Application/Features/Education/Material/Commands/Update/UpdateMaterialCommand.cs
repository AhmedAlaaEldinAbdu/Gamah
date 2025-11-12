
namespace GradeX.Application.Features.Materials.Commands.Update
{
    public class UpdateMaterialCommand : IRequest<ResponseResult<MaterialDto>>
    {
        public Guid Id { get; set; }

        public CreateMaterialDto Dto { get; set; }

    }
}