

using GradeX.Application.Features.School.Preparation.Dto;

namespace GradeX.Application.Features.School.Preparation.Command.Update
{
    public class UpdatePreparationCommand : IRequest<ResponseResult<Preparation.Dto.PreparationDto>>
    {
        public UpdatePreparationCommand(Guid id, CreatePreparationDto request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public CreatePreparationDto Request { get; set; }
    }
}
