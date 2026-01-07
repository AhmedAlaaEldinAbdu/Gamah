using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers.UploadHelper;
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
            teacher.User.Latitude = request.Latitude;
            teacher.User.Longitude = request.Longitude;
            teacher.User.LocationUrl = request.LocationUrl;

            #endregion

            #region Teacher

            teacher.Job = request.Job;
            teacher.BerthDate = request.BerthDate;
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
                    await Upload.UploadFileSmartAsync(
                        request.PictureProfilePath,
                        _hosting,
                        "Teachers/Profile");
            }

            #endregion

            #region Resume & Intro Video

            if (request.ResumeFile != null)
            {
                teacher.ResumeFile =
                    await Upload.UploadFileSmartAsync(
                        request.ResumeFile,
                        _hosting,
                        "Teachers/ResumeFile");
            }

            if (request.IntroVideo != null)
            {
                teacher.IntroVideo =
                    await Upload.UploadFileSmartAsync(
                        request.IntroVideo,
                        _hosting,
                        "Teachers/IntroVideos");
            }

            #endregion

            #region Qualifications 

            if (request.Qualifications?.Any() == true)
            {
                var qualificationRepo = _unitOfWork.Repository<TeacherQualification>();

                var oldQualifications = qualificationRepo
                    .GetAllAsTracking(x => x.TeacherId == teacher.Id)
                    .ToList();

                if (oldQualifications.Any())
                    await qualificationRepo.DeleteRangeAsync(oldQualifications);

                foreach (var q in request.Qualifications)
                {
                    await qualificationRepo.AddAsync(new TeacherQualification
                    {
                        TeacherId = request.Id,
                        LKQualificationId = q.LKQualificationId,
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
            }
            #endregion

            #region Experiences 
            if (request.Experience?.Any() == true)
            {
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

                foreach (var expDto in request.Experience)
                {
                    var experience = new Experaince
                    {
                        TeacherId = teacher.Id,
                        LKTeacherLevelId = expDto.LKTeacherLevelId,
                        SchoolName = string.IsNullOrEmpty(expDto.SchoolName) ? "N/A" : expDto.SchoolName,
                        AcademicSubSystemId = expDto.AcademicSubSystemId,
                        StartDate = expDto.StartDate,
                        EndDate = expDto.IsPresent != true ? expDto.EndDate : null,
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

                await courseRepo.DeleteRangeAsync(oldCourses);

                foreach (var course in request.Courses)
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