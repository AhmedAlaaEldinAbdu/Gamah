
namespace GradeX.Application.Features.Classrooms.Commands.Update
{
    public class UpdateClassroomCommand : IRequest<ResponseResult<ClassroomDto>>
    {
        public Guid Id { get; set; }
        public string ImagePath { get; set; }
        public CreateClassroomDto Dto { get; set; }

    }
}