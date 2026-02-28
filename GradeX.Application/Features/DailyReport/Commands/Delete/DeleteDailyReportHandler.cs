using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.DailyReports.Commands.Delete
{
    public class DeleteDailyReportHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteDailyReportCommand, TeacherResponseResult<Guid>>
    {
        public async Task<TeacherResponseResult<Guid>> Handle(DeleteDailyReportCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
