

namespace GradeX.Application.Features.School.Invoice.Query.GetInvoiceById
{
    public class GetInvoiceByIdResponse
    {
        public Guid Id { get; set; }
        #region customer info
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? PhoneNumber { get; set; }

        #endregion
        #region school info
        public Guid SchoolBranchId { get; set; }
        public string? SchoolBranchName { get; set; }
        public SchoolInfo? SchoolInfo { get; set; }

        #endregion
        // رقم الفاتورة 
        public string? InvoiceNumber { get; set; }

        // 🔹 تاريخ الفاتورة (لازم يتضاف وبيظهر فوق في الفورم)
        public DateTime InvoiceDate { get; set; }
        // 🔹 إجمالي الفاتورة (مجموع كل البنود قبل الخصم)
        public decimal TotalAmount { get; set; }   // المبلغ

        // 🔹 إجمالي الخصومات (مجموع الخصومات على كل البنود)
        public decimal? TotalDiscount { get; set; }  // الخصم

        // 🔹 صافي الفاتورة (بعد الخصم + الضريبة لو موجودة)
        public decimal NetAmount { get; set; }  // اجمالى المبلغ
        // 🔹 نسبة الضريبة (اللي في الفورم تحت)
        public decimal? TaxPercentage { get; set; }  // القيمة المضافه


        //  طريقة السداد (نقداً / فيزا) ← )
        public InvoicePaymentType PaymentType { get; set; }

        // 🔹 وسيلة السداد (Apple Pay - حساب بنكي - محفظة...)
        public Guid PaymentMethodId { get; set; }
        public string? PaymentMethodName{ get; set; }

        // 🔹 المرحلة التعليمية (رياض أطفال - ابتدائي...)
        public Guid? GradeId { get; set; }
        public string? GradeName { get; set; }
        public Guid? ClassroomId { get; set; }
        public string? ClassroomName { get; set; }
        public InvoiceStatus Status { get; set; } // Draft , Paid , Cancelled

        public string? ReceiptUrl { get; set; }  // مستند الدفع 

        public decimal? PaidAmount {  get; set; }  // مجموع الدفعات

        // المستحق (محسوب)

        public decimal? DueAmount { get; set; }

        public DateTime? DueDate { get; set; } // تاريخ الاستحقاق

        


        // 🔹 التصنيفات  (اللي في الجدول: بند - مبلغ - خصم)
        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
    }

    public class InvoiceItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } // بند (رسوم دراسية - باص - نشاط)

        public decimal Amount { get; set; }
        //public decimal Discount { get; set; }
    }
    public class SchoolInfo
    {
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? WebSite { get; set; }
        public string? LandlineNumber { get; set; }
        public string? CommunicationOfficer { get; set; }
        public string? City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string? Neighborhood { get; set; }
        public string? Region { get; set; }
        public string? Street { get; set; }
        public string? buildingNumber { get; set; }
        public string? TaxNumber { get; set; } //الرقم الضريبي

    }


}
