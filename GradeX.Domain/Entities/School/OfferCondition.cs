using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.School
{
    public class OfferCondition : BaseAuditableEntity
    {
        public Guid OfferId { get; set; }
        public virtual Offer Offer { get; set; } = default!;

        public OfferField Field { get; set; }
        public OfferOperator Operator { get; set; }

        // تخزين مرن:
        // Guid => "xxxxxxxx-...."
        // In => "guid1,guid2"
        // Between decimal => "1000|5000"
        // bool => "true"
        // date => "2026-02-01"
        public string Value { get; set; } = default!;
    }
}
