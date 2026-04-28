using GradeX.Domain.Entities.School.Contracts;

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
            .GetAllAsTracking(x => x.Id == request.Dto.Id)
            .Include(x => x.WithdrawalPeriods) 
            .FirstOrDefaultAsync(cancellationToken);

            if (entity is null)
                return ResponseResult<bool>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);

            foreach (var wpDto in request.Dto.WithdrawalPeriods ?? [])
            {
                var existing = entity.WithdrawalPeriods
                    .FirstOrDefault(w => w.Id == wpDto.Id);

                if (existing != null)
                {
                    existing.Semester = wpDto.Semester;
                    existing.WithdrawalPeriodText = wpDto.WithdrawalPeriodText;
                    existing.AdminFeeDiscountPercentage = wpDto.AdminFeeDiscountPercentage;
                    existing.TotalFees = wpDto.TotalFees;
                    existing.WithdrawalTime = wpDto.WithdrawalTime;
                }
                else
                {
                    entity.WithdrawalPeriods.Add(new WithdrawalPeriod
                    {
                        Semester = wpDto.Semester,
                        WithdrawalPeriodText = wpDto.WithdrawalPeriodText,
                        AdminFeeDiscountPercentage = wpDto.AdminFeeDiscountPercentage,
                        TotalFees = wpDto.TotalFees,
                        WithdrawalTime = wpDto.WithdrawalTime,
                        SchoolContractId = entity.Id
                    });
                }
            }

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
