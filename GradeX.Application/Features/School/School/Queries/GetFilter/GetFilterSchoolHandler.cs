namespace GradeX.Application.Features.School.School.Queries.GetFilter
{
    public class GetFilterSchoolHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetFilterSchoolQuery, ResponseResult<List<GetFilterSchoolDto>>>
    {


        public async Task<ResponseResult<List<GetFilterSchoolDto>>> Handle(GetFilterSchoolQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            var items = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                       .GetAllAsTracking()
                      .Select(x => new GetFilterSchoolDto
                      {
                          SchoolId= x.SchoolId,
                          SchoolName= $"{(lang == "en" ?x.School.NameEn : x.School.NameAr)} - {x.City}",
                          Grades =x.School.AcademicSystem.AcademicsystemSubSystem
                               .SelectMany(sub => sub.AcademicSubSystem.Grades)
                                   .Select(g => new FilterGradeDto
                                   {
                                       GradeId = g.Id,
                                       GradeName = lang == "en" ? g.NameEn : g.NameAr,
                                       Classrooms =g.Classrooms.Select (c=> new FilterClassDto
                                       {
                                           ClassId=c.Id,
                                           ClassName = lang == "en" ? c.NameEn : c.Name,

                                       }).ToList()
                                   }).ToList()

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<List<GetFilterSchoolDto>>.Error("NOT_FOUND");


           

            return ResponseResult<List<GetFilterSchoolDto>>.Success(items, "RETRIEVED_SUCCESSFULLY");
        }
    }

}