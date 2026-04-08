using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmAppointment
{
    public class ConfirmAppointmentCommand : IRequest<TeacherResponseResult<bool>>
    {
        public Guid InterviewId { get; set; }
    }

    public class ConfirmAppointmentHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ConfirmAppointmentCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ConfirmAppointmentCommand request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            var Interview = await unitOfWork.Repository<Interview>().GetAllAsNoTracking(x => x.Id == request.InterviewId && x.Teacher.UserId == UserId).FirstOrDefaultAsync();
            if (Interview == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            Interview.IsConfirmed = true;


            await unitOfWork.Repository<Interview>().UpdateAsync(Interview);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["RETRIEVED_SUCCESSFULY"]);
        }
    }
}
