using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Contract.Dto
{
    /// <summary>
    /// الـ Response النهائي — بيرجع بيانات العقد + رابط الـ PDF
    /// </summary>
    public class ContractResultDto
    {
        public ContractDataDto ContractData { get; set; } = default!;

        /// <summary>
        /// مسار الـ PDF المُولَّد  →  مثال: /PdfFolder/Contract_xxx.pdf
        /// </summary>
        public string PdfUrl { get; set; } = string.Empty;
    }
}