using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers.Dto
{
    public class ReturnModelDTO
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public dynamic Record { get; set; }

    }
}
