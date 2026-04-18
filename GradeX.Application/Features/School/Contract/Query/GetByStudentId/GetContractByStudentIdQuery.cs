using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Query.GetByStudentId
{
    public class GetContractByStudentIdQuery : IRequest<ResponseResult<ContractDataDto>>
    {
        public Guid StudentId { get; set; }
    }
}
