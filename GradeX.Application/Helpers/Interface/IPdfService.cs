using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Helpers.Services
{
    public interface IPdfService
    {
        Task<string> GenerateContractPdfAsync(ContractDataDto data);
    }
}