using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmInterview
{
    public class ConfirmInterviewCommand : IRequest<ResponseResult<bool>>
    {
        public Guid StudentId { get; set; }
        public Guid SchoolBrancheId { get; set; }

    }

    public class ConfirmInterviewHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ConfirmInterviewCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(ConfirmInterviewCommand request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            var Interview = await unitOfWork.Repository<StudentInterview>().GetAllAsNoTracking(x => x.SchoolBranchesId == request.SchoolBrancheId && x.StudentId == request.StudentId ).FirstOrDefaultAsync();
            if (Interview == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            Interview.IsConfirmed = true;


            await unitOfWork.Repository<StudentInterview>().UpdateAsync(Interview);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["CONFIRMED_SUCCESSFULY"]);
        }
    }
}
