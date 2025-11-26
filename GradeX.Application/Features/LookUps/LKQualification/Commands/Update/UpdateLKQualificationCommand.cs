
namespace GradeX.Application.Features.LKQualifications.Commands.Update
{
    public class UpdateLKQualificationCommand : IRequest<ResponseResult<LKQualificationDto>>
    {
        public Guid Id { get; set; }

        public CreateLKQualificationDto Dto { get; set; }

    }
}