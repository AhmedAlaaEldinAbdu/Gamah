namespace GradeX.Application.Features.School.School.Queries.GetFilter
{
    public class GetFilterSchoolHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetFilterSchoolQuery, ResponseResult<List<GetFilterSchoolDto>>>
    {
        public async Task<ResponseResult<List<GetFilterSchoolDto>>> Handle(GetFilterSchoolQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            var items = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                       .GetAllAsTracking()
                      .Select(x => new GetFilterSchoolDto
                      {
                          SchoolId = x.Id,
                          SchoolName = lang == "en" ? x.School.NameEn : x.School.NameAr,
                          Grades = x.School.AcademicSubSystemSchools
                          .SelectMany(sub => sub.AcademicSubSystem.Grades)
                          .Select(g => new FilterGradeDto
                          {
                              GradeId = g.Id,
                              GradeName = lang == "en" ? g.NameEn : g.NameAr,
                              Classrooms = g.Classrooms.Select(c => new FilterClassDto
                              {
                                  ClassId = c.Id,
                                  ClassName = lang == "en" ? c.NameEn : c.Name,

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