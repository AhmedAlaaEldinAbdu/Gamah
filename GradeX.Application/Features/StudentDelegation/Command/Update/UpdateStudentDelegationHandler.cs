
using GradeX.Application.Features.StudentDelegation.Dto;
using GradeX.Application.Features.StudentDelegation.Query.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.StudentDelegation.Command.Update
{
    public class UpdateStudentDelegationHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting, IMediator _mediator) : 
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
                var path = await Upload.UploadFileSmartAsync(
                    request.Dto.IdentityImagePath, _hosting, "StudentDelegation/" + Guid.NewGuid() + "Attachments");

                if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                {
                    return ResponseResult<StudentDelegationDto>.Error(path);
                }
                entity.IdentityImagePath = path;
            }
            if (request.Dto.DrivingLicenseImagePath != null)
            {
                var path = await Upload.UploadFileSmartAsync(
                    request.Dto.DrivingLicenseImagePath, _hosting, "StudentDelegation/" + Guid.NewGuid() + "Attachments");

                if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                {
                    return ResponseResult<StudentDelegationDto>.Error(path);
                }
                entity.DrivingLicenseImagePath = path;
            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentDelegationByIdQuery(entity.Id));

            return ResponseResult<StudentDelegationDto>.Success(dto.Data, "UPDATED_SUCCESSFULY");
        }
    }
}
