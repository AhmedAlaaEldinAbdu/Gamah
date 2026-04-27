

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdResponse
    {
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }
        public int? WeeksCount { get; set; }

        public List<Days>? Days { get; set; }
        public List<AttendanceStatus>? AttendanceStatusDto { get; set; } = new List<AttendanceStatus>();
    }

    public class AttendanceStatus
    {
        //public Days Day { get; set; }   // أو int حسب عندك
        public DateTime? Date { get; set; }   // أو int حسب عندك
        public TeacherAttendStatus? Status { get; set; } // Present / Absent / Leave
    }
     public enum TeacherAttendStatus

    {
        Present = 1, // حاضر
        Absent, // غائب
        Late, // متأخر 
        EarlyLeave, // خارج مبكؤ
        Leave   //  اجازه
    }

}
