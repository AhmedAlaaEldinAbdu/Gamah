using GradeX.Application.Features.School.School.Queries.GetByIdMobile;

public class GetSchoolByIdMobileQueryHandler(
    IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetSchoolByIdMobileQuery, ResponseResult<GetSchoolByIdMobileDto>>
{
    public async Task<ResponseResult<GetSchoolByIdMobileDto>> Handle(
        GetSchoolByIdMobileQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lang = request.Language?.ToLower() ?? "ar";

            var schoolData = await _unitOfWork
            .Repository<GradeX.Domain.Entities.School.SchoolBranches>()
            .GetAllAsNoTracking(b =>
                b.Id == request.SchoolBranchId &&
                b.School.SchoolStatus == SchoolStatus.Accept)
            .Select(b => new GetSchoolByIdMobileDto
            {
                SchoolBranchId = b.Id,
                NameBranch = lang == "en" ? b.School.NameEn : b.School.NameAr,
                City = b.City,
                CodeSchoolCity = b.CodeSchoolCity,
                Neighborhood = b.Neighborhood,
                Region = b.Region,
                Street = b.Street,
                Email = b.School.Email,
                WebSite = b.School.WebSite,
                PhoneNumber = b.School.PhoneNumber,
                LandlineNumber = b.School.LandlineNumber,
                SchoolImagesAttachments = b.SchoolAttacments.Select(laf => new GetAllSchoolImageAttachmentMobileDto
                {
                    Id = laf.Id,
                    AttachmentFile = laf.FileUrl
                }).ToList() ?? new List<GetAllSchoolImageAttachmentMobileDto>(),
                Teachers = b.Teachers
                 .Select(t => new GetAllTeacherMobileDto
                 {
                     Id = t.Id,
                     UserId = t.UserId,
                     FullName = t.User.FullName ?? "",
                     PictureProfilePath = t.PictureProfilePath ?? "",
                     LKTeacherLevel = t.LKTeacherLevel == null ? null : new GetAllLkTeacherLevelMobileDto
                     {
                         Id = t.LKTeacherLevel.Id,
                         Name = lang == "en" ? t.LKTeacherLevel.EnglishName : t.LKTeacherLevel.ArabicName
                     },
                     LKAdministrativePosition = t.LKAdministrativePosition == null ? null : new GetAllLKAdminstrativeMobileDto
                     {
                         Id = t.LKAdministrativePosition.Id,
                         Name = lang == "en" ? t.LKAdministrativePosition.EnglishName : t.LKAdministrativePosition.ArabicName
                     }
                 }).ToList(),
                Facilities = b.School.Facilities
                    .Select(f => new GetAllFacilitiesMobileDto
                    {
                        Id = f.Id,
                        Name = lang == "en" ? f.EnglishName : f.ArabicName,
                        Description = f.Description ?? "",
                        ImageUrl = f.ImageUrl ?? ""
                    }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
            if (schoolData == null)
                return ResponseResult<GetSchoolByIdMobileDto>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<GetSchoolByIdMobileDto>.Success(
                schoolData,
                _localizer["RETRIEVED_SUCCESSFULLY"]);

        }
        catch
        {
            throw;
        }
    }
}
