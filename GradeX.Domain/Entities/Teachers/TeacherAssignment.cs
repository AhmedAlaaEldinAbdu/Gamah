using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherAssignment : BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }

        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set;}

        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }

        public virtual ICollection<TeacherAssignmentClassroom> Classrooms { get; set; }
            = new HashSet<TeacherAssignmentClassroom>();

        public virtual ICollection<TeacherAssignmentBook> Books { get; set; }
            = new HashSet<TeacherAssignmentBook>();
    }

}
