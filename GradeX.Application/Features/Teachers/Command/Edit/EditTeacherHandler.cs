using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using System.Globalization;

namespace GradeX.Application.Features.Teachers.Command.Edit
{
    public class EditTeacherHandler(
        IUnitOfWork _unitOfWork,
        IMediator _mediator,
        IUploadService _uploadService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<EditTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
            EditTeacherCommand request,
            CancellationToken cancellationToken)
        {
            try {
                var teacherRepo = _unitOfWork.Repository<Teacher>();

                var teacher = teacherRepo
                    .GetAllAsTracking(x => x.Id == request.Id)
                    .FirstOrDefault();

                if (teacher == null)
                    throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

                #region UserData

                teacher.User.FullName = request.FullName;
                teacher.User.LKCountryId = request.LKCountryId;
                teacher.User.appLanguage = request.appLanguage;
                teacher.User.userType = request.UserType;
                teacher.User.Email = request.Email;
                teacher.User.CountryCode = request.CountryCode;
                teacher.User.PhoneNumber = request.PhoneNumber;
                teacher.User.CityId = request.CityId;
                teacher.User.RegionId = request.RegionId;
                teacher.User.DistrictName = request.DistrictName;
                teacher.User.StreetName = request.StreetName;
                teacher.User.BuildingNumber = request.BuildingNumber;
                teacher.User.LocationUrl = request.LocationUrl;

                double? lat = null;
                double? lng = null;

                if (!string.IsNullOrEmpty(request.Latitude))
                {
                    lat = double.Parse(request.Latitude, CultureInfo.InvariantCulture);
                }

                if (!string.IsNullOrEmpty(request.Longitude))
                {
                    lng = double.Parse(request.Longitude, CultureInfo.InvariantCulture);
                }
                

                #endregion

                #region Teacher

                teacher.Job = request.Job;
                teacher.BerthDate = request.BirthDate;
                teacher.NationalityId = request.NationalityId;
                teacher.Indrodaction = request.Indrodaction;
                teacher.SocialStatus = request.SocialStatus;
                teacher.IdentityType = request.IdentityType;
                teacher.IdentityNumber = request.IdentityNumber;

                #endregion

                #region ProfilePicture

                if (request.PictureProfilePath != null)
                {
                    teacher.PictureProfilePath =
                        await _uploadService.UploadFileSmartAsync(
                            request.PictureProfilePath,
                            "Teachers/Profile");
                }

                #endregion

                #region Resume & Intro Video

                if (request.ResumeFile != null)
                {
                    teacher.ResumeFile =
                        await _uploadService.UploadFileSmartAsync(
                            request.ResumeFile,
                            "Teachers/ResumeFile");
                }

                if (request.IntroVideo != null)
                {
                    teacher.IntroVideo =
                        await _uploadService.UploadFileSmartAsync(
                            request.IntroVideo,
                            "Teachers/IntroVideos");
                }

                #endregion

                #region Materials 

                if (request.Materials?.Any() == true)
                {
                    var materialRepo = _unitOfWork.Repository<Domain.Entities.Teachers.TeacherMaterial>();

                    var oldMaterials = materialRepo
                        .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                        .ToList();

                    if (oldMaterials.Any())
                        await materialRepo.DeleteRangeAsync(oldMaterials);

                    foreach (var m in request.Materials)
                    {
                        await materialRepo.AddAsync(new Domain.Entities.Teachers.TeacherMaterial
                        {
                            TeacherId = request.Id,
                            MaterialId = m.MaterialId
                        });
                    }
                }
                #endregion

                #region Qualifications

                if (request.Qualifications.Any() == true)
                {
                    var qualificationRepo = _unitOfWork.Repository<TeacherQualification>();

                    var oldQualifications = qualificationRepo
                        .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                        .ToList();

                    var requestQualificationsIds = request.Qualifications
                        .Where(x => x.Id.HasValue)
                        .Select(x => x.Id.Value)
                        .ToList();

                    var experiencesToDelete = oldQualifications
                        .Where(x => !requestQualificationsIds.Contains(x.Id))
                        .ToList();

                    await qualificationRepo.DeleteRangeAsync(experiencesToDelete);

                    foreach (var q in request.Qualifications)
                    {
                        var existing = oldQualifications.FirstOrDefault(x =>
                            x.Id == q.Id);

                        if (existing != null)
                        {
                            // UPDATE
                            existing.GraduationYear = q.GraduationYear;
                            existing.CountryUniversityId = q.CountryUniversityId;
                            existing.LKUniversityId = q.LKUniversityId;
                            existing.College = q.College;
                            existing.Specialty = q.Specialty;
                            existing.QualificationStudyType = q.QualificationStudyType;

                            var filePath = existing.certificateUrl;

                            if (q.certificateUrl != null)
                            {
                                var attachment = await _uploadService.UploadFileSmartAsync(
                                    q.certificateUrl,
                                    "Teachers/Qualifications");

                                existing.certificateUrl = attachment;
                            }
                        }
                        else
                        {
                            // ADD
                            await qualificationRepo.AddAsync(new TeacherQualification
                            {
                                TeacherId = teacher.Id,
                                LKQualificationId = q.LKQualificationId,
                                GraduationYear = q.GraduationYear,
                                CountryUniversityId = q.CountryUniversityId,
                                LKUniversityId = q.LKUniversityId,
                                College = q.College,
                                Specialty = q.Specialty,
                                QualificationStudyType = q.QualificationStudyType,
                                certificateUrl = q.certificateUrl != null
                                    ? await _uploadService.UploadFileSmartAsync(
                                        q.certificateUrl,
                                        "Teachers/Qualifications")
                                    : null
                            });
                        }
                    }
                }

                #endregion

                #region Experiences

                if (request.Experience.Any() == true)
                {
                    var experienceRepo = _unitOfWork.Repository<Experaince>();
                    var stageRepo = _unitOfWork.Repository<ExperainceStage>();
                    var attachmentRepo = _unitOfWork.Repository<ExperainceAttachment>();

                    var oldExperiences = experienceRepo
                        .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                        .ToList();
                    var requestExperienceIds = request.Experience
                        .Where(x => x.Id.HasValue)
                        .Select(x => x.Id.Value)
                        .ToList();

                    var experiencesToDelete = oldExperiences
                        .Where(x => !requestExperienceIds.Contains(x.Id))
                        .ToList();

                    await experienceRepo.DeleteRangeAsync(experiencesToDelete);


                    foreach (var expDto in request.Experience)
                    {
                        var experience = oldExperiences
                            .FirstOrDefault(x => x.Id == expDto.Id);

                        if (experience != null)
                        {
                            experience.LKTeacherLevelId = expDto.LKTeacherLevelId;
                            experience.SchoolName = expDto.SchoolName;
                            experience.AcademicSubSystemId = expDto.AcademicSubSystemId;
                            experience.StartDate = expDto.StartDate;
                            experience.EndDate = expDto.IsPresent != true ? expDto.EndDate : null;
                            experience.IsPresent = expDto.IsPresent;

                            #region Stages
                            if (expDto.Stages?.Any() == true)
                            {
                                var oldStages = stageRepo
                                    .GetAllAsTracking(x => x.ExperainceId == experience.Id)
                                    .ToList();

                                await stageRepo.DeleteRangeAsync(oldStages);

                                foreach (var stage in expDto.Stages)
                                {
                                    await stageRepo.AddAsync(new ExperainceStage
                                    {
                                        ExperainceId = experience.Id,
                                        LKSchoolStageId = stage.LKSchoolStageId
                                    });
                                }
                            }
                            #endregion
                            #region Attachments

                            var oldExpAttachments = attachmentRepo
                                .GetAllAsTracking(x => x.ExperainceId == experience.Id)
                                .ToList();

                            foreach (var att in expDto.Attachments ?? Enumerable.Empty<EditTeacherExperienceAttachmentDto>())
                            {
                                var oldFilePath = oldExpAttachments.FirstOrDefault(a => a.Id == att.Id)?.FilePath;

                                if (att.File != null)
                                {
                                    var newFilePath = await _uploadService.UploadFileSmartAsync(
                                        att.File,
                                        "Teachers/Experiences");

                                    if (oldExpAttachments.Any(a => a.Id == att.Id))
                                    {
                                        var oldAttachment = oldExpAttachments.First(a => a.Id == att.Id);
                                        oldAttachment.FilePath = newFilePath;
                                    }
                                    else
                                    {
                                        await attachmentRepo.AddAsync(new ExperainceAttachment
                                        {
                                            ExperainceId = experience.Id,
                                            FilePath = newFilePath
                                        });
                                    }
                                }
                            }

                            #endregion

                        }
                        else
                        {
                            var newExperience = new Experaince
                            {
                                TeacherId = teacher.Id,
                                LKTeacherLevelId = expDto.LKTeacherLevelId,
                                SchoolName = expDto.SchoolName,
                                AcademicSubSystemId = expDto.AcademicSubSystemId,
                                StartDate = expDto.StartDate,
                                EndDate = expDto.IsPresent != true ? expDto.EndDate : null,
                                IsPresent = expDto.IsPresent
                            };

                            await experienceRepo.AddAsync(newExperience);

                            foreach (var stage in expDto.Stages)
                            {
                                await stageRepo.AddAsync(new ExperainceStage
                                {
                                    ExperainceId = newExperience.Id,
                                    LKSchoolStageId = stage.LKSchoolStageId
                                });
                            }

                            foreach (var att in expDto.Attachments)
                            {
                                if (att.File != null)
                                {
                                    await attachmentRepo.AddAsync(new ExperainceAttachment
                                    {
                                        ExperainceId = newExperience.Id,
                                        FilePath = await _uploadService.UploadFileSmartAsync(
                                            att.File,
                                            "Teachers/Experiences")
                                    });
                                }
                            }
                        }
                    }
                }

                #endregion
                #region Languages
                if (request.Languages?.Any() == true)
                {
                    var languageRepo = _unitOfWork.Repository<TeacherLanguage>();

                    var oldLanguages = languageRepo
                        .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                        .ToList();

                    await languageRepo.DeleteRangeAsync(oldLanguages);

                    foreach (var lang in request.Languages)
                    {
                        await languageRepo.AddAsync(new TeacherLanguage
                        {
                            TeacherId = teacher.Id,
                            LKLanguageId = lang.LKLanguageId,
                            LKLanguageLevelId = lang.LKLanguageLevelId
                        });
                    }
                }
                #endregion

                #region Courses

                if (request.Courses?.Any() == true)
                {
                    var courseRepo = _unitOfWork.Repository<TrainingCourse>();

                    var oldCourses = courseRepo
                        .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                        .ToList();

                    var requestCourseIds = request.Courses
                        .Where(x => x.Id.HasValue)
                        .Select(x => x.Id.Value)
                        .ToList();

                    var experiencesToDelete = oldCourses
                        .Where(x => !requestCourseIds.Contains(x.Id))
                        .ToList();

                    await courseRepo.DeleteRangeAsync(experiencesToDelete);

                    foreach (var courseDto in request.Courses)
                    {
                        var existingCourse = oldCourses
                            .FirstOrDefault(x => x.Id == courseDto.Id);

                        if (existingCourse != null)
                        {
                            existingCourse.Name = courseDto.Name;
                            existingCourse.ProviderName = courseDto.ProviderName;
                            existingCourse.StartDate = courseDto.StartDate;
                            existingCourse.EndDate = courseDto.EndDate;

                            var oldFilePath = existingCourse.CertificateImage;

                            if (courseDto.CertificateImage != null)
                            {
                                var newFilePath = await _uploadService.UploadFileSmartAsync(
                                    courseDto.CertificateImage,
                                    "Teachers/Courses");

                                existingCourse.CertificateImage = newFilePath;
                            }
                        }
                        else
                        {
                            await courseRepo.AddAsync(new TrainingCourse
                            {
                                TeacherId = teacher.Id,
                                Name = courseDto.Name,
                                ProviderName = courseDto.ProviderName,
                                StartDate = courseDto.StartDate,
                                EndDate = courseDto.EndDate,
                                CertificateImage = courseDto.CertificateImage != null && courseDto.CertificateImage.Length > 0
                                    ? await _uploadService.UploadFileSmartAsync(
                                        courseDto.CertificateImage,
                                        "Teachers/Courses")
                                    : null
                            });
                        }
                    }
                }
                #endregion


                await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().UpdateAsync(teacher);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var response = await _mediator.Send(new GetTeacherByIdMobileQuery());
                return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, _localizer["UPDATED_SUCCESSFULY"]);
            }
            catch (Exception)
            {
                throw;
            }
            }
    }
}