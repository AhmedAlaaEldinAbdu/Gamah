using GradeX.Application.Features.Parent.Command.Registration;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GradeX.Domain.Constants.PermissionConstants;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration, IOTPService _oTPService) : IRequestHandler<RegistrationTeacherCommand, ResponseResult<GetTeacherByIdDto>>
    {
        
        public async Task<ResponseResult<GetTeacherByIdDto>> Handle(RegistrationTeacherCommand request, CancellationToken cancellationToken)
        {
         
                var UserDto = _mapper.Map<UserRegisterDto>(request);

            var user = await _userRegistration.RegisterUserAsync(UserDto);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetTeacherByIdDto>.Error(errors);
            }

            try
            {
                var Teacher = new Domain.Entities.Teachers.Teacher
            {
                UserId = user.Value.Id,
                NationalityId=request.NationalityId,
                BerthDate=request.BerthDate,
                Job = request.Job,
                SchoolBrancheId = request.ShcoolBranchId,
                };
            await _unitOfWork.Repository<Teacher>().AddAsync(Teacher);

            await _oTPService.ResendOtpAsync(user.Value.PhoneNumber, user.Value.CountryCode);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = await _mediator.Send(new GetTeacherByIdQuery { Id = Teacher.Id });

            return ResponseResult<GetTeacherByIdDto>.Success(new GetTeacherByIdDto(), "ADDED_SUCCESSFULY");
        }
            catch (Exception ex)
            {
                await _userManager.DeleteAsync(user.Value);

                return ResponseResult<GetTeacherByIdDto>.Error(ex.Message);
            }
            }
    }

}