


namespace GradeX.Application.Features.School.AcademicCalendar.Command.Delete
{
    public class DeleteAcademicCalendarHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteAcademicCalendarCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteAcademicCalendarCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }
}
