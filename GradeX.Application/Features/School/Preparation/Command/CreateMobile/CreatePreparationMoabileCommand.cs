using GradeX.Application.Features.School.Preparation.Dto;


namespace GradeX.Application.Features.School.Preparation.Command.CreateMobile
{
    public class CreatePreparationMoabileCommand : IRequest<TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public CreatePreparationDto Request { get; set; }

        public CreatePreparationMoabileCommand(CreatePreparationDto request)
        {
            Request = request;
        }
    }
}
