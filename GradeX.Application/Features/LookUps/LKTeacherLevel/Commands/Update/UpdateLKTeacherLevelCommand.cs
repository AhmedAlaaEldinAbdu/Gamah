
namespace GradeX.Application.Features.LKTeacherLevels.Commands.Update
{
    public class UpdateLKTeacherLevelCommand : IRequest<ResponseResult<LKTeacherLevelDto>>
    {
        public Guid Id { get; set; }

        public CreateLKTeacherLevelDto Dto { get; set; }

    }
}