namespace GradeX.Application.Features.DailyReports.Queries.GetAll
{
    public class GetAllDailyReportHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAllDailyReportsQuery, TeacherResponseResult<GetAllDailyReportDto>>
    {
        public async Task<TeacherResponseResult<GetAllDailyReportDto>> Handle(GetAllDailyReportsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>()
                .GetAllAsTracking(x =>
                (string.IsNullOrEmpty( request.Search)|| x.ReportNumber.Contains( request.Search)) &&
                (request.TeacherId == null || x.TeacherId == request.TeacherId) &&
                (request.StudentId == null || x.DailyReportStudents.Any(s => s.StudentId == request.StudentId)) &&
                (request.ClassroomId == null || x.ClassroomId == request.ClassroomId) &&
                (request.GradeId == null || x.GradeId == request.GradeId) &&
                (request.AcademicLevel == null || x.AcademicLevel == request.AcademicLevel) &&
                (request.BehaviorLevel == null || x.BehaviorLevel == request.BehaviorLevel) &&
                (request.HealthLevel == null || x.HealthLevel == request.HealthLevel) &&
                (request.Date == null || x.Created.Date == request.Date.Value.Date),
                request.PageIndex, request.PageSize, ref pagination)
                .Select(x => new DailyReportDto
                {
                    Id = x.Id,
                    TeacherId = x.TeacherId,
                    ReportNumber= x.ReportNumber,
                    AcademicLevel = x.AcademicLevel,
                    BehaviorLevel = x.BehaviorLevel,
                    ClassroomId = x.ClassroomId,
                    AssignmentType = x.AssignmentType,
                    ClassroomName = lang.Localize(x.Classroom.Name, x.Classroom.NameEn),
                    HealthLevel = x.HealthLevel,
                    GradeId = x.GradeId,
                    GradeName = lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                    Students = x.DailyReportStudents.Select(s => new studentReport
                    {
                        Id = s.StudentId,
                        Name = s.Student.FirstName + " " + s.Student.SecondName + " " + s.Student.ThirdName + " " + s.Student.FourthName,
                        StudentPicture = s.Student.ProfilePicture,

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

            return TeacherResponseResult<GetAllDailyReportDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}