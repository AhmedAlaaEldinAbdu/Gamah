namespace GradeX.Application.Features.Student.AssignToClassroom
{
    public class AssignToClassroomCommand : IRequest<ResponseResult<string>>
    { 
        public Guid StudentId  { get; set; }
        public Guid Classrommid { get; set; }
    }
}
