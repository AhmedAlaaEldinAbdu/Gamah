using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Teachers;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Teachers.Command.Edit
{
    internal class EditTeacherHandler(
        IUnitOfWork _unitOfWork,
        IMediator _mediator,
        IWebHostEnvironment _hosting)
        : IRequestHandler<EditTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
            EditTeacherCommand request,
            CancellationToken cancellationToken)
        {
            var teacherRepo = _unitOfWork.Repository<Teacher>();

            var teacher = teacherRepo
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException("Teacher not found");

            var dto = request.Dto;

            #region User Data

            teacher.User.FullName = dto.FullName;
            teacher.User.LKCountryId = dto.LKCountryId;
            teacher.User.appLanguage = dto.appLanguage;
            teacher.User.userType = dto.UserType;
            teacher.User.Email = dto.Email;
            teacher.User.CountryCode = dto.CountryCode;
            teacher.User.PhoneNumber = dto.PhoneNumber;
            teacher.User.CityId = dto.CityId;
            teacher.User.RegionId = dto.RegionId;
            teacher.User.DistrictName = dto.DistrictName;
            teacher.User.StreetName = dto.StreetName;
            teacher.User.BuildingNumber = dto.BuildingNumber;
            teacher.User.Latitude = dto.Latitude;
            teacher.User.Longitude = dto.Longitude;
            teacher.User.LocationUrl = dto.LocationUrl;

            #endregion

            #region Teacher Basic Info

            teacher.Job = dto.Job;
            teacher.BerthDate = dto.BerthDate;
            teacher.NationalityId = dto.NationalityId;
            teacher.Indrodaction = dto.Indrodaction;
            teacher.SocialStatus = dto.SocialStatus;
            teacher.IdentityType = dto.IdentityType;
            teacher.IdentityNumber = dto.IdentityNumber;

            #endregion

            #region Profile Picture

            if (dto.PictureProfilePath != null)
            {
                teacher.PictureProfilePath =
                    await Upload.UploadFileSmartAsync(
                        dto.PictureProfilePath,
                        _hosting,
                        "Teachers/Profile");
            }

            #endregion

            #region Resume & Intro Video

            if (!string.IsNullOrEmpty(dto.ResumeFile))
                teacher.ResumeFile = dto.ResumeFile;

            if (dto.IntroVideo != null)
            {
                teacher.IntroVideo =
                    await Upload.UploadFileSmartAsync(
                        dto.IntroVideo,
                        _hosting,
                        "Teachers/IntroVideos");
            }

            #endregion

            #region Qualifications 

            var qualificationRepo = _unitOfWork.LKRepository<LKQualification>();

            var oldQualifications = qualificationRepo
                .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                .ToList();

            if (oldQualifications.Any())
                await qualificationRepo.DeleteRangeAsync(oldQualifications);

            foreach (var q in dto.Qualifications)
            {
                await qualificationRepo.AddAsync(new LKQualification
                {
                    Id = q.LKQualificationId,
                    GraduationYear = q.GraduationYear,
                    College = q.College,
                    Specialty = q.Specialty,
                    QualificationStudyType = q.QualificationStudyType,
                    certificateUrl = q.certificateUrl != null
                        ? await Upload.UploadFileSmartAsync(
                            q.certificateUrl,
                            _hosting,
                            "Teachers/Qualifications")
                        : null
                });
            }

            #endregion

            #region Experiences (DELETE & ADD)

            var experienceRepo = _unitOfWork.Repository<Experaince>();
            var stageRepo = _unitOfWork.Repository<ExperainceStage>();
            var attachmentRepo = _unitOfWork.Repository<ExperainceAttachment>();

            var oldExperiences = experienceRepo
                .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                .ToList();

            foreach (var oldExp in oldExperiences)
            {
                var stages = stageRepo
                    .GetAllAsTracking(x => x.ExperainceId == oldExp.Id)
                    .ToList();

                var attachments = attachmentRepo
                    .GetAllAsTracking(x => x.ExperainceId == oldExp.Id)
                    .ToList();

                await stageRepo.DeleteRangeAsync(stages);
                await attachmentRepo.DeleteRangeAsync(attachments);
            }

            await experienceRepo.DeleteRangeAsync(oldExperiences);

            foreach (var expDto in dto.Experience)
            {
                var experience = new Experaince
                {
                    TeacherId = teacher.Id,
                    LKTeacherLevelId = expDto.LKTeacherLevelId,
                    SchoolName = expDto.SchoolName,
                    StartDate = expDto.StartDate,
                    EndDate = expDto.IsPresent ? null : expDto.EndDate,
                    IsPresent = expDto.IsPresent
                };

                await experienceRepo.AddAsync(experience);

                foreach (var stage in expDto.Stages)
                {
                    await stageRepo.AddAsync(new ExperainceStage
                    {
                        Experaince = experience,
                        LKSchoolStageId = stage.LKSchoolStageId
                    });
                }

                foreach (var att in expDto.Attachments)
                {
                    await attachmentRepo.AddAsync(new ExperainceAttachment
                    {
                        Experaince = experience,
                        FilePath = await Upload.UploadFileSmartAsync(
                             att.File,
                             _hosting,
                             "Teachers/Experiences")
                    });
                }
            }

            #endregion

            #region Languages

            var languageRepo = _unitOfWork.Repository<TeacherLanguage>();

            var oldLanguages = languageRepo
                .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                .ToList();

            await languageRepo.DeleteRangeAsync(oldLanguages);

            foreach (var lang in dto.Languages)
            {
                await languageRepo.AddAsync(new TeacherLanguage
                {
                    TeacherId = teacher.Id,
                    LKLanguageId = lang.LKLanguageId,
                    LKLanguageLevelId = lang.LKLanguageLevelId
                });
            }

            #endregion

            #region Courses 

            var courseRepo = _unitOfWork.Repository<TrainingCourse>();

            var oldCourses = courseRepo
                .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                .ToList();

            await courseRepo.DeleteRangeAsync(oldCourses);

            foreach (var course in dto.Courses)
            {
                await courseRepo.AddAsync(new TrainingCourse
                {
                    TeacherId = teacher.Id,
                    Name = course.Name,
                    ProviderName = course.ProviderName,
                    StartDate = course.StartDate,
                    EndDate = course.EndDate,
                    CertificateImage =
                         await Upload.UploadFileSmartAsync(
                             course.CertificateImage,
                             _hosting,
                             "Teachers/Courses")
                });
            }

            #endregion

            await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().UpdateAsync(teacher);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = await _mediator.Send(new GetTeacherByIdMobileQuery { UserId = teacher.UserId });
            return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "UPDATED_SUCCESSFULY");
        }
    }
}