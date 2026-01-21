namespace GradeX.Application.Features.Classrooms.Commands.Create
{
    public class CreateClassroomCommand : IRequest<ResponseResult<List<ClassroomDto>>>
    {
        public List<CreateClassroomDto> Dtos { get; set; } = new List<CreateClassroomDto>();
    }
}
