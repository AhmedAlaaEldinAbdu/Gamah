
namespace GradeX.Application.Features.RequestAppointments.Commands.Delete
{
    public class DeleteRequestAppointmentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteRequestAppointmentCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteRequestAppointmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<RequestAppointment>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<RequestAppointment>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
