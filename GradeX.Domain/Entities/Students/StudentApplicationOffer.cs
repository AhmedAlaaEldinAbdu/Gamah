using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Students
{
    public class StudentApplicationPaidService : BaseAuditableEntity
    {
        public Guid TuitionFeesPaidServiceId { get; set; }
        public virtual TuitionFeesPaidService TuitionFeesPaidService { get; set; }
        public Guid StudentApplicationId { get; set; }
        public virtual StudentApplication StudentApplication { get; set; }
    }
}
