
namespace GradeX.Application.Features.LKTeacherLevels.Queries.GetById
{
    public class GetLKTeacherLevelByIdQuery : IRequest<ResponseResult<LKTeacherLevelDto>>
    {
        public Guid Id { get; set; }

    }
}