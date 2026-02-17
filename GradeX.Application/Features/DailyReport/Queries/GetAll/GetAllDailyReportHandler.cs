
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.DailyReports.Queries.GetAll
{
    public class GetAllDailyReportHandler(IUnitOfWork _unitOfWork,ICurrentLanguage _currentLanguage) : IRequestHandler<GetAllDailyReportsQuery, TeacherResponseResult<GetAllDailyReportDto>>
    {


        public async Task<TeacherResponseResult<GetAllDailyReportDto>> Handle(GetAllDailyReportsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<DailyReport>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new DailyReportDto
                      {
                          Id = x.Id,
                          TeacherId= x.TeacherId,
                          AcademicLevel= x.AcademicLevel,
                          BehaviorLevel= x.BehaviorLevel,
                          ClassroomId= x.ClassroomId,
                          AssignmentType= x.AssignmentType,
                          ClassroomName=lang.Localize(x.Classroom.Name,x.Classroom.NameEn),
                          HealthLevel= x.HealthLevel,
                          GradeId= x.GradeId,
                          GradeName=lang.Localize(x.Grade.NameAr,x.Grade.NameEn),
                          Students=x.DailyReportStudents.Select(s=> new studentReport
                          {
                              Id=s.StudentId,
                              Name=s.Student.FirstName+" "+ s.Student.SecondName + " " + s.Student.ThirdName + " " + s.Student.FourthName 
                          }).ToList()


                      })
                        .ToList();



        


            var response = new GetAllDailyReportDto
            {
                DailyReportDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetAllDailyReportDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}