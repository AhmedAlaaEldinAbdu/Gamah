

namespace GradeX.Application.Features.School.Preparation.Command.DeleteMobile
{
    public class DeletePreparationMobileCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeletePreparationMobileCommand(Guid id)
        {
            Id = id;
        }
    }
}
