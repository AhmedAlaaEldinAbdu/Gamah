namespace GradeX.Application.Features.School.Contract.Command.RequestContractSign
{
    public record RequestContractSignCommand(Guid StudentId): IRequest<ResponseResult<string>>;
}
