namespace GradeX.Application.Features.School.School.Queries.GetFilter
{
    public class GetFilterSchoolHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer,
        ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetFilterSchoolQuery, ResponseResult<List<GetFilterSchoolDto>>>
    {
        public async Task<ResponseResult<List<GetFilterSchoolDto>>> Handle(GetFilterSchoolQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                       .GetAllAsTracking()
                      .Select(x => new GetFilterSchoolDto
                      {
                          SchoolId = x.Id,
                          SchoolName = lang.Localize(x.School.NameAr ?? "", x.School.NameEn ?? ""),
                          Grades = x.School.AcademicSubSystemSchools
                          .SelectMany(sub => sub.AcademicSubSystem.Grades)
                          .Select(g => new FilterGradeDto
                          {
                              GradeId = g.Id,
                              GradeName = lang.Localize(g.NameAr ?? "", g.NameEn ?? ""),
                              Classrooms = g.Classrooms.Select(c => new FilterClassDto
                              {
                                  ClassId = c.Id,
                                  ClassName = lang.Localize(c.Name ?? "", c.NameEn ?? ""),

                              }).ToList()
                          }).ToList()
                      })
                        .ToList();


            if (!items.Any())
                return ResponseResult<List<GetFilterSchoolDto>>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<List<GetFilterSchoolDto>>.Success(items, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}