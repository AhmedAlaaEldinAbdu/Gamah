using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using Error = GradeX.Application.Common.Response.Error;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherHandler(
        IUnitOfWork _unitOfWork,
        IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration,
        IOTPService _oTPService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<RegistrationTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
    RegistrationTeacherCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            Teacher teacher = null;
            ApplicationUser userValue = null;

            try
            {
                var teacherMaterials = request.MaterialId
                    .Select(materialId => new TeacherMaterial { MaterialId = materialId })
                    .ToList();

                teacher = new Teacher
                {
                    NationalityId = request.NationalityId,
                    BerthDate = request.BirthDate,
                    Job = request.Job,
                    TeacherMaterials = teacherMaterials
                };

                await _unitOfWork.Repository<Teacher>().AddAsync(teacher);
                await _unitOfWork.SaveChangesAsync();

                var UserDto = _mapper.Map<UserRegisterDto>(request);
                var user = await _userRegistration.RegisterUserAsync(UserDto);
                userValue = user.Value;

                if (!user.IsSuccess)
                {
                    await _unitOfWork.RollbackAsync();

                    var errorDetails = user.Errors.Select(e => new details
                    {
                        parameter = "Registeration",
                        message = _localizer[e]
                    }).ToList();

                    throw new ValidationException(
                        new Error(
                            message: _localizer["REGISTRATION_FAILED"],
                            code: "VALIDATION_ERROR",
                            type: "ValidationError",
                            details: errorDetails
                        )
                    );
                }

                teacher.UserId = userValue.Id;
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                await _oTPService.ResendOtpAsync(userValue.PhoneNumber, userValue.CountryCode);

                var response = await _mediator.Send(new GetTeacherByIdMobileQuery());

                return TeacherResponseResult<GetTeacherByIdDto>.Success(
                    response.Data, _localizer["ADDED_SUCCESSFULY"]);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new SystemException(_localizer["AnErrorOccurred"], ex);
            }
        }
    }
}