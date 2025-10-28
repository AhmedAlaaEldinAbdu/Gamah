using Ardalis.Result;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration, IOTPService _oTPService) : IRequestHandler<RegistrationParentCommand, Ardalis.Result.Result<string>>
    {
        public async Task<Ardalis.Result.Result<string>> Handle(RegistrationParentCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRegistration.RegisterUserAsync(request.UserRegisterDto);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }


            var parent = new Domain.Entities.Parents.Parent
            {
                UserId = user.Value.Id
            };
            await _unitOfWork.Repository<Domain.Entities.Parents.Parent>().AddAsync(parent);

            await _oTPService.ResendOtpAsync(user.Value.PhoneNumber);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Ardalis.Result.Result.Success(user.Value.Id, "ADDED_SUCCESSFULY");
        }
    }

}