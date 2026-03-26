using GradeX.Application.Features.School.School.Queries.GetByIdMobile;

public class GetSchoolByIdMobileQueryHandler(
    IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
    : IRequestHandler<GetSchoolByIdMobileQuery, ResponseResult<GetSchoolByIdMobileDto>>
{
    public async Task<ResponseResult<GetSchoolByIdMobileDto>> Handle(
        GetSchoolByIdMobileQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lang = _currentLanguage.Language;

            var schoolData = await _unitOfWork
            .Repository<GradeX.Domain.Entities.School.SchoolBranches>()
            .GetAllAsNoTracking(b =>
                b.Id == request.SchoolBranchId &&
                b.School.SchoolStatus == SchoolStatus.Accept)
            .Select(b => new GetSchoolByIdMobileDto
            {
                SchoolBranchId = b.Id,
                NameBranch = lang.Localize(b.School.NameAr ?? "", b.School.NameEn ?? ""),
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
                         Name = lang.Localize(t.LKTeacherLevel.ArabicName ?? "", t.LKTeacherLevel.EnglishName ?? "")
                     },
                     LKAdministrativePosition = t.LKAdministrativePosition == null ? null : new GetAllLKAdminstrativeMobileDto
                     {
                         Id = t.LKAdministrativePosition.Id,
                         Name = lang.Localize(t.LKAdministrativePosition.ArabicName ?? "", t.LKAdministrativePosition.EnglishName ?? "")
                     }
                 }).ToList(),
                Facilities = b.School.Facilities
                    .Select(f => new GetAllFacilitiesMobileDto
                    {
                        Id = f.Id,
                        Name = lang.Localize(f.ArabicName ?? "", f.EnglishName ?? ""),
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
