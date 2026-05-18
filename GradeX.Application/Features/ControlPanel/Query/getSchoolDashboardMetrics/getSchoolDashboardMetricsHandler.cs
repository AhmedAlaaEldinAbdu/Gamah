using GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics.Dto;

namespace GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics
{
    public class getSchoolDashboardMetricsHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<getSchoolDashboardMetricsQuery, ResponseResult<getSchoolDashboardMetricsDto>>
    {
        public async Task<ResponseResult<getSchoolDashboardMetricsDto>> Handle(
            getSchoolDashboardMetricsQuery request, CancellationToken cancellationToken)
        {
            var applications = _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
            .GetAllAsNoTracking(sa => sa.Student.SchoolBrancheId == request.SchoolBranchId)
            .ToList();

            var grouped = applications
                .GroupBy(sa => sa.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            var totalStudentApplications = new TotalStudentApplicationsDto
            {
                TotalAcceptance = grouped.GetValueOrDefault(StudentApplicationStatus.Accept, 0),

                TotalRejection = grouped.GetValueOrDefault(StudentApplicationStatus.Reject, 0),

                TotalPending =
                    grouped.GetValueOrDefault(StudentApplicationStatus.Pending, 0) +
                    grouped.GetValueOrDefault(StudentApplicationStatus.InterviewScheduled, 0),

                TotalMissingData =
                    grouped.GetValueOrDefault(StudentApplicationStatus.EditRequest, 0) +
                    grouped.GetValueOrDefault(StudentApplicationStatus.Edited, 0),
            };

            var dashboardMetrics = new getSchoolDashboardMetricsDto
            {
                TotalTeachers = _unitOfWork.Repository<Teacher>()
                    .GetAllAsNoTracking(t => t.SchoolBrancheId == request.SchoolBranchId)
                    .Count(),

                TotalStudents = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.SchoolBrancheId == request.SchoolBranchId)
                    .Count(),

                TotalClasses = _unitOfWork.Repository<Domain.Entities.Education.Classroom>()
                    .GetAllAsNoTracking(c => c.SchoolBrancheId == request.SchoolBranchId)
                    .Count(),

                TotalStudentsRequests = applications.Count,

                TotalStudentApplications = totalStudentApplications
            };

            return ResponseResult<getSchoolDashboardMetricsDto>.Success(dashboardMetrics);
        }
    }
}