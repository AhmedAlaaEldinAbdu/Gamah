using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherAssignmentClassroom : BaseEntity
    {
        public Guid TeacherAssignmentId { get; set; }
        public virtual TeacherAssignment TeacherAssignment { get; set; }

        public Guid ClassroomId { get; set; }
        public virtual Classroom Classroom { get; set; }
    }

}
