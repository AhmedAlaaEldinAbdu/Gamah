
using GradeX.Application.Features.School.Preparation.Dto;

namespace GradeX.Application.Features.School.Preparation.Command.UpdateMobile
{
    public class UpdatePreparationMobileCommand : IRequest<TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public UpdatePreparationMobileCommand(Guid id, CreatePreparationDto request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public CreatePreparationDto Request { get; set; }
    
    }
}
