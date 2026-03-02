namespace GradeX.Application.Features.Materials.Commands.Delete
{
    public class DeleteMaterialHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteMaterialCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(request.Id);
            if (material == null)
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);

            var linkedBooks = _unitOfWork.Repository<BookGrade>()
                                .GetAllAsNoTracking(bg => bg.MaterialId == material.Id);

            // لو مرتبطة بكتب و ForceDelete=false، نرجع رسالة تحذيرية
            if (linkedBooks.Any() && !request.ForceDelete)
            {
                return ResponseResult<Guid>.Error(
                    _localizer["This material is linked to one or more books. Are you sure you want to delete it?"]);
            }

            // لو ForceDelete=true أو مش مرتبطة بأي كتب، نمسح كل شيء
            foreach (var book in linkedBooks)
                await _unitOfWork.Repository<BookGrade>().DeleteAsync(book);

            await _unitOfWork.Repository<Material>().DeleteAsync(material);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(material.Id, _localizer["DELETED_SUCCESSFULLY"]);
        }
    }
}
