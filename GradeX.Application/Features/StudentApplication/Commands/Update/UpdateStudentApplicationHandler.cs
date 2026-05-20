using GradeX.Application.Features.StudentApplications.Queries.GetById;

namespace GradeX.Application.Features.StudentApplications.Commands.Update
{
    public class UpdateStudentApplicationHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, 
        IMediator _mediator, IUploadService _uploadService)
        : IRequestHandler<UpdateStudentApplicationCommand, ResponseResult<StudentApplicationDto>>
    {
        public async Task<ResponseResult<StudentApplicationDto>> Handle(UpdateStudentApplicationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);

            entity.SchoolBrancheId = request.Dto.SchoolBrancheId;
            entity.StudentId = request.Dto.StudentId;
            entity.GradeId = request.Dto.GradeId;
            entity.TuitionFeesId = request.Dto.TuitionFeesId;
            entity.lKPaymentMethodId = request.Dto.lKPaymentMethodId;
            entity.Total = request.Dto.Total;
            entity.Status = request.Status;
            entity.IdentityType = request.Dto.IdentityType;
            entity.FatherName = request.Dto.FatherName;
            entity.MotherName = request.Dto.MotherName;

            if (request.Dto.StudentPhoto != null)
                entity.StudentPhotoPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.StudentPhoto, "StudentApplication/Images");

            if (request.Dto.EducationalCustody != null)
                entity.EducationalCustodyPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.EducationalCustody, "StudentApplication/Files");

            if (request.Dto.GuardianIdentity != null)
                entity.GuardianIdentityPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.GuardianIdentity, "StudentApplication/Files");

            if (request.Dto.VaccinationCertificate != null)
                entity.VaccinationCertificatePath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.VaccinationCertificate, "StudentApplication/Files");

            if (request.Dto.LastEducationCertificate != null)
                entity.LastEducationCertificatePath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.LastEducationCertificate, "StudentApplication/Files");

            if (request.Dto.FamilyCardPath != null)
                entity.FamilyCardPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.FamilyCardPath, "StudentApplication/Files");

            if (request.Dto.MotherIdentity != null)
                entity.MotherIdentityPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.MotherIdentity, "StudentApplication/Files");
            if (request.Dto.FatherIdentity != null)
            {
                entity.FatherIdentityPath = await _uploadService.UploadImageAsync(request.Dto.FatherIdentity, "StudentApplication/Files");
            }
            if (request.Dto.FatherEducationalCertificate != null)
            {
                entity.FatherEducationalCertificatePath = await _uploadService.UploadImageAsync(request.Dto.FatherEducationalCertificate, "StudentApplication/Files");
            }
            if (request.Dto.MotherEducationalCertificate != null)
            {
                entity.MotherEducationalCertificatePath = await _uploadService.UploadImageAsync(request.Dto.MotherEducationalCertificate, "StudentApplication/Files");
            }
            if(entity.StudentAspplicationPaidService.Any())
                await _unitOfWork.Repository<StudentApplicationPaidService>().DeleteRangeAsync(entity.StudentAspplicationPaidService);

            if (entity.StudentApplicationBooks.Any())
                await _unitOfWork.Repository<StudentApplicationBook>().DeleteRangeAsync(entity.StudentApplicationBooks);

            await  _unitOfWork.Repository<StudentApplicationOffer>()
                .DeleteRangeAsync(entity.StudentApplicationOffers);

            entity.StudentAspplicationPaidService =
                request.Dto.PaidServiceIds
                    .Select(id => new StudentApplicationPaidService
                    {
                        TuitionFeesPaidServiceId = id
                    })
                    .ToList();
            entity.StudentApplicationBooks =
                request.Dto.Books
                    .Select(id => new StudentApplicationBook
                    {
                        BookId = id
                    })
                    .ToList();

            //entity.StudentApplicationOffers =
            //    request.Dto.OfferIds
            //        .Select(id => new StudentApplicationOffer
            //        {
            //            OfferId = id
            //        })
            //        .ToList();

            if (entity.Status== StudentApplicationStatus.EditRequest)
            {
                entity.Status = StudentApplicationStatus.Edited;
            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}