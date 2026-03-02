using GradeX.Application.Features.StudentDelegation.Dto;
using GradeX.Application.Features.StudentDelegation.Query.GetById;

namespace GradeX.Application.Features.StudentDelegation.Command.Update
{
    public class UpdateStudentDelegationHandler(
        IUnitOfWork _unitOfWork, IUploadService _uploadService, IMediator _mediator, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<UpdateStudentDelegationCommand, ResponseResult<StudentDelegationDto>>
    {
        public async Task<ResponseResult<StudentDelegationDto>> Handle(UpdateStudentDelegationCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>()
                       .GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            entity.StudentId = request.Dto.StudentId;
            entity.MobileNumber = request.Dto.MobileNumber;
            entity.FullName = request.Dto.FullName;
            entity.OtherPersonName = request.Dto.OtherPersonName;
            entity.CarPlateNumbers = request.Dto.CarPlateNumbers;
            entity.CarPlateLetters = request.Dto.CarPlateLetters;
            entity.PersonType = request.Dto.PersonType;
            entity.IdentityNumber = request.Dto.IdentityNumber;
            entity.DurationType = request.Dto.DurationType;
            entity.EndDate = request.Dto.EndDate;
            entity.StartDate = request.Dto.StartDate;

            if (request.Dto.IdentityImagePath != null)
            {
                var path = await _uploadService.UploadFileSmartAsync(
                    request.Dto.IdentityImagePath, "StudentDelegation/" + Guid.NewGuid() + "Attachments");

                entity.IdentityImagePath = path;
            }
            if (request.Dto.DrivingLicenseImagePath != null)
            {
                var path = await _uploadService.UploadFileSmartAsync(
                    request.Dto.DrivingLicenseImagePath, "StudentDelegation/" + Guid.NewGuid() + "Attachments");

                entity.DrivingLicenseImagePath = path;
            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentDelegationByIdQuery(entity.Id));

            return ResponseResult<StudentDelegationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULY"]);
        }
    }
}
