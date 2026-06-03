namespace GradeX.Application.Features.School.Contract.Dto
{
    public class ContractItemDto
    {
        public string StudentName { get; set; }
        public string ContractNumber { get; set; }
        public DateTime SignedAt { get; set; }
        public string PdfUrl { get; set; }

        public bool IsSigned{ get; set; }=false;
    }
}
