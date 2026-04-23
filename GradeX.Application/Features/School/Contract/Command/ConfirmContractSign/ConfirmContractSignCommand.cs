using GradeX.Application.Features.School.Contract.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Command.ConfirmContractSign
{
    public record ConfirmContractSignCommand(Guid StudentId, string Otp) : IRequest<ResponseResult<ContractResultDto>>;
}
