using GradeX.Application.Features.Teachers.Command.Registration;
using GradeX.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Common.Mapper
{
 
    public partial class MappingProfile
    {
        public void TeacherMapping()
        {
            CreateMap<RegistrationTeacherCommand, UserRegisterDto>().ReverseMap();

        }
    }
}
