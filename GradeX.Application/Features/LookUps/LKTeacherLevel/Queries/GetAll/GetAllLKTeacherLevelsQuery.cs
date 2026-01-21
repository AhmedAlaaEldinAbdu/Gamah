
namespace GradeX.Application.Features.LKTeacherLevels.Queries.GetAll
{
    public class GetAllLKTeacherLevelsQuery : IRequest<ResponseResult<GetAllLKTeacherLevelDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}