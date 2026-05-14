using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.DailyReports.Queries.GetById
{
    public class GetDailyReportByIdHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetDailyReportByIdQuery, TeacherResponseResult<DailyReportDto>>
    {
        public async Task<TeacherResponseResult<DailyReportDto>> Handle(GetDailyReportByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = _currentLanguage.Language;
                var entity = await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new DailyReportDto
                            {
                                Id = x.Id,
                                TeacherId = x.TeacherId,
                                ReportNumber = x.ReportNumber,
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
                            .FirstOrDefaultAsync(cancellationToken);


                if (entity == null)
                    throw new NotFoundException("NOT_FOUND");


                return TeacherResponseResult<DailyReportDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}