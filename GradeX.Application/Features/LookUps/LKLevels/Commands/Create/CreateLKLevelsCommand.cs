
namespace GradeX.Application.Features.LKLevels.Commands.Create
{
    public class CreateLKLevelsCommand : IRequest<ResponseResult<LKLevelsDto>>
    {
        public CreateLKLevelsDto Dto { get; set; }
    }
}


