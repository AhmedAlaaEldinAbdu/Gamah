
namespace GradeX.Application.Features.Materials.Commands.Delete
{
    public class DeleteMaterialHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteMaterialCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Material>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Material>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
