using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers.Dto
{
    public class NotificationDTO
    {
        public string? UserId { get; set; }

        public IEnumerable<string>? UserIds { get; set; }
    }
}
