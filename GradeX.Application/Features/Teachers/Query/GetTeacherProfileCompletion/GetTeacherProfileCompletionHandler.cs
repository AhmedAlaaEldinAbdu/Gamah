using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetTeacherProfileCompletion;
using Microsoft.Extensions.Localization;

public class GetTeacherProfileCompletionHandler(
    IUnitOfWork _unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetTeacherProfileCompletionQuery, TeacherResponseResult<GetTeacherProfileCompletionDto>>
{
    public async Task<TeacherResponseResult<GetTeacherProfileCompletionDto>> Handle(
        GetTeacherProfileCompletionQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id.ToString();

        var entity = _unitOfWork.Repository<GradeX.Domain.Entities.Teachers.Teacher>()
            .GetAllAsNoTracking(x => x.UserId == userId)
            .Select(x => new
            {
                x.PictureProfilePath,
                x.Indrodaction,
                x.SocialStatus,
                x.IdentityType,
                x.IdentityNumber,
                x.ResumeFile,
                x.IntroVideo,

                x.User.CityId,
                x.User.RegionId,
                x.User.Latitude,
                x.User.Longitude,
                x.User.LocationUrl,

                Qualifications = x.Qualifications.Any(),
                Experience = x.Experainces.Any(),
                Languages = x.TeacherLanguages.Any(),
                Courses = x.TrainingCourses.Any(),
                Materials = x.TeacherMaterials.Any()
            })
            .FirstOrDefault();

        if (entity == null)
            throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

        int percentage = 0;
        var missing = new List<string>();

        // ================= BASIC (30%) =================
        int basicFilled = 0;
        int basicTotal = 6;

        if (!string.IsNullOrEmpty(entity.PictureProfilePath)) basicFilled++;
        if (!string.IsNullOrEmpty(entity.Indrodaction)) basicFilled++;
        if (entity.SocialStatus != null) basicFilled++;
        if (entity.IdentityType != null && !string.IsNullOrEmpty(entity.IdentityNumber)) basicFilled++;
        if (!string.IsNullOrEmpty(entity.ResumeFile)) basicFilled++;
        if (!string.IsNullOrEmpty(entity.IntroVideo)) basicFilled++;

        var basicScore = (double)basicFilled / basicTotal * 30;
        percentage += (int)Math.Round(basicScore);
        if (basicFilled == 0) missing.Add(_localizer["BASIC_INFO"]);

        // ================= EXPERIENCE (25%) =================
        if (entity.Experience)
            percentage += 25;
        else
            missing.Add(_localizer["EXPERIENCE"]);

        // ================= QUALIFICATIONS (15%) =================
        if (entity.Qualifications)
            percentage += 15;
        else
            missing.Add(_localizer["QUALIFICATIONS"]);

        // ================= COURSES (10%) =================
        if (entity.Courses)
            percentage += 10;
        else
            missing.Add(_localizer["COURSES"]);

        // ================= LANGUAGES (10%) =================
        if (entity.Languages)
            percentage += 10;
        else
            missing.Add(_localizer["LANGUAGES"]);

        // ================= MATERIALS (5%) =================
        if (entity.Materials)
            percentage += 5;
        else
            missing.Add(_localizer["MATERIALS"]);

        // ================= LOCATION (5%) =================
        bool hasLocation =
            entity.CityId != null ||
            entity.RegionId != null ||
            (entity.Latitude != null && entity.Longitude != null) ||
            !string.IsNullOrEmpty(entity.LocationUrl);

        if (hasLocation)
            percentage += 5;
        else
            missing.Add(_localizer["LOCATION"]);

        var result = new GetTeacherProfileCompletionDto
        {
            CompletionPercentage = percentage,
            MissingSections = missing
        };

        return TeacherResponseResult<GetTeacherProfileCompletionDto>
                .Success(result, _localizer["RETRIEVED_SUCCESSFULLY"]);
    }
}