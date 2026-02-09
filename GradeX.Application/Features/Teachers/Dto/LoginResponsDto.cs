using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.Dto
{
    public class LoginResponsDto
    {
       public string UserId { get; set; }
        public string Token { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
    }
}
