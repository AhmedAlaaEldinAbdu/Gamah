using GradeX.Application.Features.School.School.Contract.Dto;

namespace GradeX.Application.Features.School.School.Contract.Command.Create
{
    public class CreateSchoolContractCommand : IRequest<ResponseResult<Guid>>
    {
        public CreateSchoolContractCommand(CreateSchoolContractDto dto)
        {
            Dto = dto;
        }

        public CreateSchoolContractDto Dto { get; set; }
    }
}
