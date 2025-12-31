
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.TaskStudents.Commands.Update
{
    public class UpdateTaskStudentCommand : IRequest<ResponseResult<TaskStudentDto>>
    {
        public Guid Id { get; set; }
        public List<IFormFile> Attachment {  get; set; }= new List<IFormFile>();


    }
}