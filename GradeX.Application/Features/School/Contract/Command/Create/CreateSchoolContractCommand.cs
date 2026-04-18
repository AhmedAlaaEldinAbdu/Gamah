using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Command.Create
{
    public class CreateSchoolContractCommand : IRequest<ResponseResult<bool>>
    {
        public CreateSchoolContractCommand(CreateSchoolContractDto dto)
        {
            Dto = dto;
        }

        public CreateSchoolContractDto Dto { get; set; }
    }
}
