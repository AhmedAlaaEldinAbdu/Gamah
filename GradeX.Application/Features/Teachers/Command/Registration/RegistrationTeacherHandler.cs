using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherHandler(
        UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork,
        IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration, 
        IOTPService _oTPService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<RegistrationTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(RegistrationTeacherCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            var UserDto = _mapper.Map<UserRegisterDto>(request);

            Teacher Teacher = null;
            ApplicationUser userValue = null;

            try
            {
                var teacherMaterials = request.MaterialId
                    .Select(materialId => new Domain.Entities.Teachers.TeacherMaterial { MaterialId = materialId })
                    .ToList();

                Teacher = new Domain.Entities.Teachers.Teacher
                {
                    NationalityId = request.NationalityId,
                    BerthDate = request.BirthDate,
                    Job = request.Job,
                    TeacherMaterials = teacherMaterials
                };

                await _unitOfWork.Repository<Teacher>().AddAsync(Teacher);
                await _unitOfWork.SaveChangesAsync();

                var user = await _userRegistration.RegisterUserAsync(UserDto);
                userValue = user.Value;

                if (!user.IsSuccess)
                {
                    var errorDetails = user.Errors.Select(e => new details
                    {
                        parameter = "Registeration",
                        message = _localizer[e]
                    }).ToList();

                    throw new ValidationException(
                        new GradeX.Application.Common.Response.Error(
                            message: _localizer["REGISTRATION_FAILED"],
                            code: "VALIDATION_ERROR",
                            type: "ValidationError",
                            details: errorDetails
                        )
                    );
                }

                Teacher.UserId = userValue.Id;

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                await _oTPService.ResendOtpAsync(userValue.PhoneNumber, userValue.CountryCode);

                var response = await _mediator.Send(new GetTeacherByIdMobileQuery());

                return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, _localizer["ADDED_SUCCESSFULY"]);
            }
            catch (Exception ex)
            {
            
                await _unitOfWork.BeginTransactionAsync();

                throw new SystemException(_localizer["AnErrorOccurred"], ex);
            }
        }
    }
}