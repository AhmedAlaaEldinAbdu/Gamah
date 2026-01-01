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


            try
            {
                var teacherMaterials = request.MaterialId
                    .Select(materialId => new Domain.Entities.Teachers.TeacherMaterial
                    {
                        MaterialId = materialId
                    })
                    .ToList();

                var Teacher = new Domain.Entities.Teachers.Teacher
                {
                    UserId = user.Value.Id,
                    NationalityId = request.NationalityId,
                    BerthDate = request.BirthDate,
                    Job = request.Job,
                    TeacherMaterials = teacherMaterials
                };

                await _unitOfWork.Repository<Teacher>().AddAsync(Teacher);

                await _oTPService.ResendOtpAsync(user.Value.PhoneNumber, user.Value.CountryCode);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                var response = await _mediator.Send(new GetTeacherByIdQuery { UserId = Teacher.UserId });

                return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new SystemException("AnErrorOccurred",ex);
            }
        }
    }
}