namespace GradeX.Application.Features.School.Contract.Command.Update
{
    public class UpdateSchoolContractHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    IMapper _mapper,
    IUploadService _uploadService)
    : IRequestHandler<UpdateSchoolContractCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(UpdateSchoolContractCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork
                .Repository<Domain.Entities.School.Contracts.SchoolContract>()
                .GetByIdAsync(request.Dto.Id);

            if (entity is null)
                return ResponseResult<bool>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);

            if (request.Dto.RepresentativeDocument != null)
            {
                entity.RepresentativeDocument = await _uploadService.UploadImageAsync(
                    request.Dto.RepresentativeDocument,
                    "SchoolContracts/RepresentativeDocuments"
                );
            }

            await _unitOfWork.Repository<Domain.Entities.School.Contracts.SchoolContract>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["UPDATED_SUCCESSFULY"]);
        }
    }
}
