

using GradeX.Application.Features.School.Invoice.Query.GetInvoiceById;

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoices
{
    public class GetAllInvoicesDto
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string?  CustomerName { get; set; }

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
        public  string? PaymentMethodNameAr { get; set; }
        public  string? PaymentMethodNameEn { get; set; }

        // 🔹 المرحلة التعليمية (رياض أطفال - ابتدائي...)
        public Guid? GradeId { get; set; }
        public string? GradeNameAr { get; set; }
        public string? GradeNameEn { get; set; }

        public InvoiceStatus Status { get; set; } // Draft , Paid , Cancelled

        public string? ReceiptUrl { get; set; }  // مستند الدفع 


        // 🔹 التصنيفات  (اللي في الجدول: بند - مبلغ - خصم)
        public  List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
    }
}
