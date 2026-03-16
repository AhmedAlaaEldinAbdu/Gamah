
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.EditApplicationStatus
{
    public class EditApplicationStatusHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<EditApplicationStatusCommand, ResponseResult<EditApplicationStatusResponse>>
    {
        public async Task<ResponseResult<EditApplicationStatusResponse>> Handle(EditApplicationStatusCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>().GetAllAsNoTracking(x => x.IsDeleted == false && x.Id == request.dto.ApplicationsJobAdvertisementId).FirstOrDefaultAsync();

            if (entity == null)
                return ResponseResult<EditApplicationStatusResponse>.Error(_localizer["NOT_FOUND"]);
            entity.ApplicationStatus = request.dto.ApplicationStatus;
            await _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<EditApplicationStatusResponse>.Success(new EditApplicationStatusResponse { ApplicationStatus = entity.ApplicationStatus , ApplicationsJobAdvertisementId = entity.Id} , _localizer["UPDATED_SUCCESSFULLY"]);
        }

    }
}
