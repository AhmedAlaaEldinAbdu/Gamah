using GradeX.Application.Features.StudentApplications.Queries.GetById;
using GradeX.Domain.Entities.School.RegistrationAnouncements;

namespace GradeX.Application.Features.StudentApplications.Commands.Create
{
    public class CreateStudentApplicationHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<CreateStudentApplicationCommand, ResponseResult<StudentApplicationDto>>
    {
        public async Task<ResponseResult<StudentApplicationDto>> Handle(CreateStudentApplicationCommand request, CancellationToken cancellationToken)
        {
            var RegistrationAnouncement = _unitOfWork.Repository<RegistrationAnouncementGrade>()
                .GetAllAsTracking(x => x.RegistrationAnouncement.schoolBranchId == request.Dto.SchoolBrancheId
            && x.RegistrationAnouncement.RegistrationAnouncementStatus == RegistrationAnouncementStatus.Valid).FirstOrDefault();

            if (RegistrationAnouncement == null)
            {
                return ResponseResult<StudentApplicationDto>.Error(_localizer["NO_VALID_REGISTRATION_ANNOUNCEMENT"]);
            }

            var entity = new Domain.Entities.Students.StudentApplication
            {
                SchoolBrancheId = request.Dto.SchoolBrancheId,
                StudentId = request.Dto.StudentId,
                IdentityType = request.Dto.IdentityType,
                GradeId = request.Dto.GradeId,
                TuitionFeesId = request.Dto.TuitionFeesId,
                lKPaymentMethodId = request.Dto.lKPaymentMethodId,
                Status = StudentApplicationStatus.Pending,
                Total = request.Dto.Total,
                HasPreviousSchool = request.Dto.HasPreviousSchool,
                PreviousSchoolName = request.Dto.PreviousSchoolName,
                GuardianName = request.Dto.GuardianName,
                RelationshipType = request.Dto.RelationshipType,
                FatherName = request.Dto.FatherName,
                MotherName = request.Dto.MotherName,
                StudentAspplicationPaidService = request.Dto.PaidServiceIds
                .Select(id => new StudentApplicationPaidService { TuitionFeesPaidServiceId = id })
                .ToList(),
                StudentApplicationBooks = request.Dto.Books
                .Select(id => new StudentApplicationBook { BookId = id })
                .ToList(),
            };

            if (request.Dto.StudentPhoto != null)
            {
                entity.StudentPhotoPath = await _uploadService.UploadImageAsync(request.Dto.StudentPhoto, "StudentApplication/Images");
            }

            if (request.Dto.EducationalCustody != null)
            {
                entity.EducationalCustodyPath = await _uploadService.UploadImageAsync(request.Dto.EducationalCustody, "StudentApplication/Images");
            }
            if (request.Dto.GuardianIdentity != null)
            {
                entity.GuardianIdentityPath = await _uploadService.UploadImageAsync(request.Dto.GuardianIdentity, "StudentApplication/Images");
            }
            if (request.Dto.VaccinationCertificate != null)
            {
                entity.VaccinationCertificatePath = await _uploadService.UploadImageAsync(request.Dto.VaccinationCertificate, "StudentApplication/Images");
            }
            if (request.Dto.LastEducationCertificate != null)
            {
                entity.LastEducationCertificatePath = await _uploadService.UploadImageAsync(request.Dto.LastEducationCertificate, "StudentApplication/Images");
            }

            if (request.Dto.FamilyCardPath != null)
            {
                entity.FamilyCardPath = await _uploadService.UploadFileSmartAsync(
                    request.Dto.FamilyCardPath, "StudentApplication/Files");
            }
            if (request.Dto.FatherIdentity != null)
            {
                entity.FatherIdentityPath = await _uploadService.UploadImageAsync(request.Dto.FatherIdentity, "StudentApplication/Files");
            }
            if (request.Dto.FatherEducationalCertificate != null)
            {
                entity.FatherEducationalCertificatePath = await _uploadService.UploadImageAsync(request.Dto.FatherEducationalCertificate, "StudentApplication/Files");
            }
            if (request.Dto.MotherIdentity != null)
            {
                entity.MotherIdentityPath = await _uploadService.UploadImageAsync(request.Dto.MotherIdentity, "StudentApplication/Files");
            }
            if (request.Dto.MotherEducationalCertificate != null)
            {
                entity.MotherEducationalCertificatePath = await _uploadService.UploadImageAsync(request.Dto.MotherEducationalCertificate, "StudentApplication/Files");
            }
            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
