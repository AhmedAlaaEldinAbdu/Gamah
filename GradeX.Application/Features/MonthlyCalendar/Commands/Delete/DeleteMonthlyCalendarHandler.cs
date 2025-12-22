
namespace GradeX.Application.Features.MonthlyCalendars.Commands.Delete
{
    public class DeleteMonthlyCalendarHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteMonthlyCalendarCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteMonthlyCalendarCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<MonthlyCalendar>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<MonthlyCalendar>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
