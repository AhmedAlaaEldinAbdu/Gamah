

using GradeX.Domain.Entities.School.Invoice;

namespace GradeX.Application.Features.School.Invoice.Command.Create
{
    public class CreateInvoiceRequest
    {
        public Guid CustomerId { get; set; }

        // المدرسة / الفرع
        public Guid SchoolBranchId { get; set; }
        // رقم الفاتورة 
        public string InvoiceNumber { get; set; }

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


        //  طريقة السداد (نقداً / قسط) ← )
        public InvoicePaymentType PaymentType { get; set; }

        // 🔹 خطة التقسيط (تتفعل فقط لو طريقة السداد = قسط)
        public Guid? InstallmentPlanId { get; set; }
        // لو فاتورة لقسط معين
        public Guid? InstallmentId { get; set; } // دا  مربوط ب InstallmentPlan

        // 🔹 التصنيفات  (اللي في الجدول: بند - مبلغ - خصم)
        public  List<InvoiceItemDto> InvoiceItemDtos { get; set; } = new List<InvoiceItemDto>();

        // 🔹 وسيلة السداد (Apple Pay - حساب بنكي - محفظة...)
        public Guid PaymentMethodId { get; set; }

    }
    public class InvoiceItemDto
    {
        public string Name { get; set; }
        public string? NameEn { get; set; } // بند (رسوم دراسية - باص - نشاط)
                                           // بند (رسوم دراسية - باص - نشاط)
        public decimal Amount { get; set; }

        //public decimal Discount { get; set; }
    }
}
