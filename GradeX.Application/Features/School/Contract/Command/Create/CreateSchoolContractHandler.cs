namespace GradeX.Application.Features.School.Contract.Command.Create
{
    public class CreateSchoolContractHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    IMapper _mapper,
    IUploadService _uploadService) 
    : IRequestHandler<CreateSchoolContractCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(CreateSchoolContractCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.School.Contracts.SchoolContract>(request.Dto);

            if (request.Dto.RepresentativeDocument != null)
            {
                entity.RepresentativeDocument = await _uploadService.UploadImageAsync(
                    request.Dto.RepresentativeDocument,
                    "SchoolContracts/RepresentativeDocuments"
                );
            }

            foreach (var wp in entity.WithdrawalPeriods)
            {
                var exists = await _unitOfWork
                    .Repository<Domain.Entities.School.Contracts.WithdrawalPeriod>()
                    .GetAllAsNoTracking(x =>
                        x.SchoolContract.SchoolBranchesId == request.Dto.SchoolBranchId &&
                        x.Semester == wp.Semester &&
                        x.WithdrawalTime == wp.WithdrawalTime)
                    .AnyAsync(cancellationToken);

                if (exists)
                    return ResponseResult<bool>.Error(_localizer["DUPLICATE_WITHDRAWAL_PERIOD"]);
            }

            await _unitOfWork.Repository<Domain.Entities.School.Contracts.SchoolContract>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
