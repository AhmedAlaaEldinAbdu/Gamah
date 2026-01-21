
namespace GradeX.Application.Features.Citys.Commands.Delete
{
    public class DeleteCityHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteCityCommand, Ardalis.Result.Result<Guid>>
    {


        public async Task<Ardalis.Result.Result<Guid>> Handle(DeleteCityCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<City>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            await _unitOfWork.LKRepository<City>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
