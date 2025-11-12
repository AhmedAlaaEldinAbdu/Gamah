
namespace GradeX.Application.Features.Materials.Queries.GetById
{
    public class GetMaterialByIdQuery : IRequest<ResponseResult<MaterialDto>>
    {
        public Guid Id { get; set; }
    }
}