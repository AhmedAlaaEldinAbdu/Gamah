namespace GradeX.Application.Features.StudentApplications.Commands.EditRequest
{
    public class EditRequestCommand :  IRequest<ResponseResult<StudentApplicationDto>>
    {
        public Guid StudentApplication {  get; set; }
        public string EditRequest { get; set; }
    }
}
