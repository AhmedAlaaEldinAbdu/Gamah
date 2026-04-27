namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByStudentId
{
    public class GetAcademicCalendarByStudentIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAcademicCalendarByStudentIdQuery, ResponseResult<GetAcademicCalendarByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetAcademicCalendarByStudentIdResponse>> Handle(GetAcademicCalendarByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var student = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                         .GetAllAsTracking(x => x.Id == request.StudentId)
                         .Include(x=> x.Grade)
                         .FirstOrDefault();
           
            if (student == null)
            {
                return ResponseResult<GetAcademicCalendarByStudentIdResponse>.Error("STUDENT_NOT_FOUND");
            }
            var gradeId = student.GradeId ?? Guid.Empty;
            var branchId = student.SchoolBrancheId ?? Guid.Empty;
            var calender = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                          .GetAllAsTracking(x => x.SchoolBrancheId == branchId && x.GradeId == gradeId)
                          .Select(x => new GetAcademicCalendarByStudentIdResponse()
                          {
                              StudyEndDate = x.StudyEndDate,
                              StudyStartDate = x.StudyStartDate,
                              WeeksCount = x.WeeksCount,
                              Days = x.DaySchedules.Where(x => !x.IsDeleted)
                                    .SelectMany(ds => ds.Days)
                                    .Select(d => d.Day)
                                    .Distinct()
                                    .ToList()

                          }).FirstOrDefault();

            return ResponseResult<GetAcademicCalendarByStudentIdResponse>.Success(calender, "RETRIVED_SUCCESSFULY");
                          
        }
    }
}
