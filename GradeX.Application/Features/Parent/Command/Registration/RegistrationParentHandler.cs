using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer,
        IMediator _mediator, IUserRegistration _userRegistration, IOTPService _oTPService)
        : IRequestHandler<RegistrationParentCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(RegistrationParentCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRegistration.RegisterUserAsync(request.UserRegisterDto);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }


            var parent = new Domain.Entities.Parents.Parent
            {
                UserId = user.Value.Id
            };
            await _unitOfWork.Repository<Domain.Entities.Parents.Parent>().AddAsync(parent);

            await _oTPService.ResendOtpAsync(user.Value.PhoneNumber, user.Value.CountryCode);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = await _mediator.Send(new GetParentByIdQuery { Id = user.Value.Id });

            return ResponseResult<GetParentByIdDto>.Success(response.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}