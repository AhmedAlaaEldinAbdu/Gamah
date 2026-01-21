
namespace GradeX.Application.Features.LKLevels.Commands.Update
{
    public class UpdateLKLevelsCommand : IRequest<ResponseResult<LKLevelsDto>>
    {
        public Guid Id { get; set; }
        public CreateLKLevelsDto Dto { get; set; }

    }
}