using Ardalis.Result;
using GradeX.Application.Features.Leaves.Commands.Create;
using GradeX.Application.Features.Leaves.Queries.GetById;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Services.SharedServices.Auth;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration , IOTPService _oTPService) : IRequestHandler<RegistrationParentCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(RegistrationParentCommand request, CancellationToken cancellationToken)
        {


         var user =  await  _userRegistration.RegisterUserAsync(request.UserRegisterDto);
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