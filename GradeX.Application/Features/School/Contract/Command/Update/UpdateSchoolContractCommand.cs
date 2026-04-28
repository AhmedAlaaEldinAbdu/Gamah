using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Command.Update
{
    public class UpdateSchoolContractCommand : IRequest<ResponseResult<bool>>
    {
        public UpdateSchoolContractCommand(UpdateSchoolContractDto dto)
        {
            Dto = dto;
        }

        public UpdateSchoolContractDto Dto { get; set; }
    }
}
