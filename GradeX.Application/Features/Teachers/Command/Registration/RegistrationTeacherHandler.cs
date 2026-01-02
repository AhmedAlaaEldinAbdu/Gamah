using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork,
        IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration, IOTPService _oTPService)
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
                    var details = user.Errors.Select(error => new details
                    {
                        parameter = error switch
                        {
                            "PHONE_ALREADY_EXISTS" => "phoneNumber",
                            "EMAIL_ALREADY_EXISTS" => "email",
                            _ => "registration"
                        },
                        message = error
                    }).ToList();
            var user = await _userRegistration.RegisterUserAsync(UserDto);
            if (!user.IsSuccess)
            {
                await _unitOfWork.RollbackAsync();
                var details = user.Errors.Select(error => new details
                {
                    parameter = error switch
                    {
                        "PHONE_ALREADY_EXISTS" => "phoneNumber",
                        "EMAIL_ALREADY_EXISTS" => "email",
                        _ => "registration"
                    },
                    message = error
                }).ToList();

                    throw new ValidationException(
                        new GradeX.Application.Common.Response.Error(
                            message: "REGISTRATION_FAILED",
                            code: "VALIDATION_ERROR",
                            type: "ValidationError",
                            details: details
                        )
                    );
                }

                Teacher.UserId = userValue.Id;

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                await _oTPService.ResendOtpAsync(userValue.PhoneNumber, userValue.CountryCode);

                var response = await _mediator.Send(new GetTeacherByIdMobileQuery { UserId = Teacher.UserId });

                return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                if (userValue != null)
                {
                    try
                    {
                        await _userManager.DeleteAsync(userValue);
                    }
                    catch { }
                }

                if (Teacher != null)
                {
                    try
                    {
                        _unitOfWork.Repository<Teacher>().DeleteAsync(Teacher);
                        await _unitOfWork.SaveChangesAsync();
                    }
                    catch { }
                }

                throw new SystemException("AnErrorOccurred", ex);
                await _unitOfWork.RollbackAsync();
                throw new SystemException("AnErrorOccurred",ex);
            }
        }
    }
}