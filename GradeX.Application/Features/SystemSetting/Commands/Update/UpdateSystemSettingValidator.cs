
namespace GradeX.Application.Features.SystemSettings.Commands.Update
{
    public class UpdateSystemSettingValidator : AbstractValidator<UpdateSystemSettingCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSystemSettingValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}