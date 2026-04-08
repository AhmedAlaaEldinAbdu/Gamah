
namespace GradeX.Application.Features.LKPaymentMethods.Commands.Delete
{
    public class DeleteLKPaymentMethodHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteLKPaymentMethodCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteLKPaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKPaymentMethod>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<LKPaymentMethod>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
