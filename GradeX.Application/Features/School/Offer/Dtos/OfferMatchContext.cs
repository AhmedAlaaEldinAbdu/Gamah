using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.School.Offer.Dtos
{
    public record OfferMatchContext
    {
        // Scope
        public Guid SchoolBranchId { get; init; }
        public Guid? StudentId { get; init; }

        // Academic
        public Guid GradeId { get; init; }
        public Guid? StageId { get; init; }
        public Guid? ClassroomId { get; init; }

        public bool IsNewStudent { get; init; }
        public bool HasSibling { get; init; }
        public int SiblingsCount { get; init; }

        public string? Gender { get; init; }
        public Guid? NationalityId { get; init; }
        public int? BirthYear { get; init; }

        // Fees
        public decimal TuitionAmount { get; init; }
        public decimal ApplicationFeesAmount { get; init; }
        public decimal RemainingAmount { get; init; }
        public decimal PaidAmount { get; init; }

        public int? InstallmentsCount { get; init; }
        public bool IsInstallment { get; init; }

        // Services
        public Guid? PaidServiceId { get; init; }

        // Payment (وقت الدفع)
        public Guid? PaymentMethodId { get; init; }  
        public DateTime? PaymentDate { get; init; }
        public DateTime? DueDate { get; init; }

        public bool IsFullPayment { get; init; }
        public bool IsEarlyPayment { get; init; }

        public DateTime Now { get; init; } = DateTime.Now;
    }
}
