using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetTeacherProfileCompletion;
using Microsoft.Extensions.Localization;

public class GetTeacherProfileCompletionHandler(
    IUnitOfWork _unitOfWork,
    ICurrentUser _currentUser,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetTeacherProfileCompletionQuery,
        TeacherResponseResult<GetTeacherProfileCompletionDto>>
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
                // ================= PERSONAL INFO =================
                x.User.FullName,
                x.User.Email,
                x.User.PhoneNumber,

                x.BerthDate,
                x.NationalityId,
                x.Job,

                x.IdentityType,
                x.IdentityNumber,

                // ================= ADDRESS INFO =================
                x.User.LKCountryId,
                x.User.RegionId,
                x.User.CityId,

                // ================= OTHER TABS =================
                x.ResumeFile,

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

        // =====================================================
        // PERSONAL + ADDRESS = 70%
        // =====================================================

        int totalRequiredFields = 11;
        int filledFields = 0;

        // ================= PERSONAL INFO =================

        bool personalInfoCompleted = true;

        // الاسم
        if (!string.IsNullOrWhiteSpace(entity.FullName))
            filledFields++;
        else
            personalInfoCompleted = false;

        // البريد الإلكتروني
        if (!string.IsNullOrWhiteSpace(entity.Email))
            filledFields++;
        else
            personalInfoCompleted = false;

        // رقم الجوال
        if (!string.IsNullOrWhiteSpace(entity.PhoneNumber))
            filledFields++;
        else
            personalInfoCompleted = false;

        // تاريخ الميلاد
        if (entity.BerthDate != default)
            filledFields++;
        else
            personalInfoCompleted = false;

        // الجنسية
        if (entity.NationalityId != Guid.Empty)
            filledFields++;
        else
            personalInfoCompleted = false;

        // الوظيفة
        if (entity.Job != null)
            filledFields++;
        else
            personalInfoCompleted = false;

        // نوع الهوية
        if (entity.IdentityType != null)
            filledFields++;
        else
            personalInfoCompleted = false;

        // رقم الهوية
        if (!string.IsNullOrWhiteSpace(entity.IdentityNumber))
            filledFields++;
        else
            personalInfoCompleted = false;

        if (!personalInfoCompleted)
            missing.Add(_localizer["PERSONAL_INFORMATION"]);

        // ================= ADDRESS INFO =================

        bool addressInfoCompleted = true;

        // الدولة
        if (entity.LKCountryId != Guid.Empty)
            filledFields++;
        else
            addressInfoCompleted = false;

        // المحافظة
        if (entity.RegionId != null &&
            entity.RegionId != Guid.Empty)
            filledFields++;
        else
            addressInfoCompleted = false;

        // المدينة
        if (entity.CityId != null &&
            entity.CityId != Guid.Empty)
            filledFields++;
        else
            addressInfoCompleted = false;

        if (!addressInfoCompleted)
            missing.Add(_localizer["ADDRESS_INFORMATION"]);

        // حساب نسبة الـ 70%
        var basicInfoScore =
            ((double)filledFields / totalRequiredFields) * 70;

        percentage += (int)Math.Round(basicInfoScore);

        // =====================================================
        // RESUME = 5%
        // =====================================================

        if (!string.IsNullOrWhiteSpace(entity.ResumeFile))
            percentage += 5;
        else
            missing.Add(_localizer["RESUME"]);

        // =====================================================
        // QUALIFICATIONS = 5%
        // =====================================================

        if (entity.Qualifications)
            percentage += 5;
        else
            missing.Add(_localizer["QUALIFICATIONS"]);

        // =====================================================
        // EXPERIENCE = 5%
        // =====================================================

        if (entity.Experience)
            percentage += 5;
        else
            missing.Add(_localizer["EXPERIENCE"]);

        // =====================================================
        // LANGUAGES = 5%
        // =====================================================

        if (entity.Languages)
            percentage += 5;
        else
            missing.Add(_localizer["LANGUAGES"]);

        // =====================================================
        // COURSES = 5%
        // =====================================================

        if (entity.Courses)
            percentage += 5;
        else
            missing.Add(_localizer["COURSES"]);

        // =====================================================
        // MATERIALS = 5%
        // =====================================================

        if (entity.Materials)
            percentage += 5;
        else
            missing.Add(_localizer["MATERIALS"]);

        // حماية إضافية
        if (percentage > 100)
            percentage = 100;

        var result = new GetTeacherProfileCompletionDto
        {
            CompletionPercentage = percentage,
            MissingSections = missing.Distinct().ToList()
        };

        return TeacherResponseResult<GetTeacherProfileCompletionDto>
            .Success(result, _localizer["RETRIEVED_SUCCESSFULLY"]);
    }
}