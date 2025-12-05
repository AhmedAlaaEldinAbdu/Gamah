
namespace GradeX.Application.Features.School.School.Command.UpdateWorkingHours
{
    public class UpdateWorkingHoursCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid SchoolBrancheId { get; set; }
        public UpdateWorkingHoursRequest Request {  get; set; }

        public UpdateWorkingHoursCommand(UpdateWorkingHoursRequest request, Guid schoolBrancheId)
        {
            Request = request;
            SchoolBrancheId = schoolBrancheId;
        }
    }
}
