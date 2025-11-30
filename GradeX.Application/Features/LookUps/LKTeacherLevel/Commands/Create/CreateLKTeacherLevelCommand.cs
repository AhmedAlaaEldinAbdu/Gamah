
namespace GradeX.Application.Features.LKTeacherLevels.Commands.Create
{
    public class CreateLKTeacherLevelCommand : IRequest<ResponseResult<LKTeacherLevelDto>>
    {

        public CreateLKTeacherLevelDto Dto { get; set; }


    }
}


