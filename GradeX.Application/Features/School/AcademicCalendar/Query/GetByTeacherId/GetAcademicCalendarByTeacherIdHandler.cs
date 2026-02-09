
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<GetAcademicCalendarByTeacherIdQuery, TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>>
    {
        public async Task<TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>> Handle(GetAcademicCalendarByTeacherIdQuery request, CancellationToken cancellationToken)
        {
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                         .GetAllAsTracking(x => x.Id == request.TeacherId)
                         .Include(x => x.TeacherAssignments)
                         .FirstOrDefault();

            if (teacher == null)
            {
                throw new NotFoundException("TEACHER_NOT_FOUND");
            }
            var gradeId = teacher.TeacherAssignments.Select(x=> x.GradeId).ToList() ;
            var branchId = teacher.SchoolBrancheId ?? Guid.Empty;
            var calender = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                          .GetAllAsTracking(x => x.SchoolBrancheId == branchId && gradeId.Contains(x.GradeId ?? Guid.Empty))
                          .Select(x => new GetAcademicCalendarByTeacherIdResponse()
                          {
                              StudyEndDate = x.StudyEndDate,
                              StudyStartDate = x.StudyStartDate,
                              Days = x.DaySchedules.Where(x => !x.IsDeleted)
                                    .SelectMany(ds => ds.Days)
                                    .Select(d => d.Day)
                                    .Distinct()
                                    .ToList()

                          }).FirstOrDefault();

            return TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>.Success(calender, "RETRIVED_SUCCESSFULY");
        }
    }
}
