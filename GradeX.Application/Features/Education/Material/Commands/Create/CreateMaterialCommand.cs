
namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialCommand : IRequest<ResponseResult<MaterialDto>>
    {

        public CreateMaterialDto Dto { get; set; }


    }
}


