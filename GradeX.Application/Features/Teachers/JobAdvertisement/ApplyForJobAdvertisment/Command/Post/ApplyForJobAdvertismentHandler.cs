using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Post
{
    public class ApplyForJobAdvertismentHandler(IUnitOfWork _unitOfWork, ICurrentUser _currentUser,
        IUploadService _uploadService, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<ApplyForJobAdvertismentCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ApplyForJobAdvertismentCommand request, CancellationToken cancellationToken)
        {
            var teacher = await _unitOfWork
            .Repository<Teacher>()
            .GetAllAsNoTracking(t => t.UserId == _currentUser.Id.ToString())
            .FirstOrDefaultAsync(cancellationToken);

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            string? resumeFilePath = null;
            string? professionalLicenseAttachment = null;

            var dto = request.Dto;

            if (dto.UseProfileResume)
            {
                resumeFilePath = teacher.ResumeFile;
            }
            else if (dto.ResumeFile != null)
            {
                resumeFilePath = await _uploadService.UploadFileSmartAsync(
                    dto.ResumeFile,
                    "Teachers/Resumes");
            }
            if (dto.ProfessionalLicenseFile != null)
            {
                professionalLicenseAttachment = await _uploadService.UploadFileSmartAsync(
                    dto.ProfessionalLicenseFile,
                    "Teachers/ProfessionalLicenseAttachment");
            }

            var repo = _unitOfWork.Repository<ApplicationsJobAdvertisement>();

            var application = new ApplicationsJobAdvertisement
            {
                TeacherId = teacher.Id,
                JobAdvertisementId = dto.JobAdvertismentId,
                NoticePeriod = dto.NoticePeriod,
                NoticePeriodDate = dto.NoticePeriodDate,
                UseProfileResume = dto.UseProfileResume,
                ResumeFile = resumeFilePath,
                ProfessionalLicenseFile =professionalLicenseAttachment,
                Note = dto.Note ?? "",
                ApplicationStatus = ApplicationStatus.Pending
            };

            await _unitOfWork.Repository<ApplicationsJobAdvertisement>().AddAsync(application);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
