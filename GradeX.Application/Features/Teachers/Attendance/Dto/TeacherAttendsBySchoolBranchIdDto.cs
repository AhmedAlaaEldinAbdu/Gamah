

using NPOI.SS.Formula.Functions;

namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class TeacherAttendsBySchoolBranchIdDto
    {
        public Guid? Id { get; set; }
        public Guid? TeacherId { get; set; }
        public string TeacherFullName { get; set; }

        public List<TecherClassRoomDto>? ClassRooms { get; set; }    = new List<TecherClassRoomDto>();
        public List<TeacherGradesDto>? Grades { get; set; }    = new List<TeacherGradesDto>();
        public QualificationType? Job {  get; set; }

        public DateTime? Date { get; set; }

        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
       

        // Attendance status (Present, Absent, Late, EarlyLeave)
       // public AttendanceStatus? Status { get; set; }
        public int Status { get; set; }
        public CreatedBy? CreatedBy { get; set; }

    }

    public class CreatedBy
    {
        public Guid? CreatedById { get; set; }
        public string? CreatedByFullNane { get; set; }
        public Guid? LKAdministrativePositionId { get; set; }
        public string? AdministrativePositionNameAr { get; set; }
        public string? AdministrativePositionNameEn { get; set; }
       
    }

    public class TecherClassRoomDto
    {
        public Guid? ClassroomId { get; set; }
        public string? ClassroomNameAr { get; set; }
        public string? ClassroomNameEn { get; set; }
    }
    public class TeacherGradesDto
    {
       public Guid? GradeId { get; set; }
       public string? GradeNameAr { get; set; }
       public string? GradeNameEn { get; set; }
    }
}
