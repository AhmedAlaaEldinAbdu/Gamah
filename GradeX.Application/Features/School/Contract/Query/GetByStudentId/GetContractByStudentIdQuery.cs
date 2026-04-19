using GradeX.Application.Features.School.Contract.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Query.GetByStudentId
{
    public class GetContractByStudentIdQuery : IRequest<ResponseResult<ContractResultDto>>
    {
        public Guid StudentId { get; set; }
    }
}
