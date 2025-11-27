using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.TeacherAssignment.Dtos
{
    public class GetAllTeacherClassDto
    {
        public int GradeCount { get; set; }
        public int ClassRoomCount { get; set; }    
        public int StudentCount { get; set; }
        public int MaterailCount { get; set; }
        public int BookCount { get; set; }
        public List<GradeAssinDto> Grades { get; set; } = new List<GradeAssinDto>();


    }
    public class GradeAssinDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NameEN { get; set; }
        public List<ClassAssinDto> ClassRooms { get; set; } = new List<ClassAssinDto>();
    }
    public class ClassAssinDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NameEN { get; set; }

    }
}
