namespace GradeX.Application.Features.Student.Attendance.Queries.GetStatusByStudentId
{
    public class GetAttendanceStatusByStudentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAttendanceStatusByStudentIdQuery, ResponseResult<GetAttendanceStatusByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetAttendanceStatusByStudentIdResponse>> Handle(GetAttendanceStatusByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var student = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.dto.StudentId).FirstOrDefault();
            if(student == null)
            {
                return ResponseResult<GetAttendanceStatusByStudentIdResponse>.Error(_localizer["STUDENT_NOT_FOUND"]);
            }

            var date = request.dto.Date ?? DateTime.Now;
            var response = new GetAttendanceStatusByStudentIdResponse();
            response.StudentId = request.dto.StudentId;
            var leave = _unitOfWork.Repository<Domain.Entities.Leaves.Leave>()
                .GetAllAsNoTracking(x => !x.IsDeleted && x.StartDate.Date <= date.Date && x.EndDate.Date >= date.Date && x.LKCountryId == student.LKCountryId).FirstOrDefault();
            if (leave != null)
                response.LeaveCategory = leave.LeaveCategory;
            else
            {
                var attendace = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                    .GetAllAsNoTracking(x => !x.IsDeleted && x.StudentId == request.dto.StudentId && x.Date.Date == date.Date).FirstOrDefault();

                if (attendace != null)
                    response.Status = attendace.Status;
            }
            return ResponseResult<GetAttendanceStatusByStudentIdResponse>.Success(response ,_localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
