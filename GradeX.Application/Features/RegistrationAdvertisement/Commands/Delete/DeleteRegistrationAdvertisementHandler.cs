
namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Delete
{
    public class DeleteRegistrationAdvertisementHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteRegistrationAdvertisementCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteRegistrationAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<RegistrationAdvertisement>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<RegistrationAdvertisement>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
