namespace GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics.Dto
{
    // Dto
    public class getSchoolDashboardMetricsDto
    {
        public int TotalTeachers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalClasses { get; set; }
        public int TotalStudentsRequests { get; set; }
        public TotalStudentApplicationsDto TotalStudentApplications { get; set; }
    }

    public class TotalStudentApplicationsDto
    {
        public int TotalAcceptance { get; set; }
        public int TotalRejection { get; set; }
        public int TotalPending { get; set; }
        public int TotalMissingData { get; set; }
    }
}
