
namespace GradeX.Application.Features.LKLevels.Queries.GetById
{
    public class GetLKLevelByIdQuery : IRequest<ResponseResult<LKLevelsDto>>
    {
        public Guid Id { get; set; }
    }
}