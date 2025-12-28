

using GradeX.Application.Features.School.Preparation.Dto;

namespace GradeX.Application.Features.School.Preparation.Command.Create
{
    public class CreatePreparationCommand : IRequest<ResponseResult<Preparation.Dto.PreparationDto>>
    {
        public CreatePreparationDto Request { get; set; }

        public CreatePreparationCommand(CreatePreparationDto request)
        {
            Request = request;
        }
    }
}
