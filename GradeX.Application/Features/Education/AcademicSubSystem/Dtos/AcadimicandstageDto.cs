using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Dtos
{
    public class AcadimicandstageDto
    {
        public List<Acadimicsystemdto> AcadimicSyatem {  get; set; }= new List<Acadimicsystemdto>();
        public List<Satgedto> Stage { get; set; } = new List<Satgedto>();

    }
    public class Acadimicsystemdto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }    
    }
    public class Satgedto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
