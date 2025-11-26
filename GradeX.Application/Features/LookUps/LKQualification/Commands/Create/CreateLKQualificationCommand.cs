
namespace GradeX.Application.Features.LKQualifications.Commands.Create
{
    public class CreateLKQualificationCommand : IRequest<ResponseResult<LKQualificationDto>>
    {

        public CreateLKQualificationDto Dto { get; set; }


    }
}


