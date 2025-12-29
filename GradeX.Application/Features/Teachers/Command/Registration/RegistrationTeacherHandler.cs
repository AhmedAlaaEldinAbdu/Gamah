using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork, 
        IMapper _mapper, IMediator _mediator, IUserRegistration _userRegistration, IOTPService _oTPService) 
        : IRequestHandler<RegistrationTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {

        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(RegistrationTeacherCommand request, CancellationToken cancellationToken)
        {
            var UserDto = _mapper.Map<UserRegisterDto>(request);

            var user = await _userRegistration.RegisterUserAsync(UserDto);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return TeacherResponseResult<GetTeacherByIdDto>.UnAuthenticated(errors);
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

                var response = await _mediator.Send(new GetTeacherByIdQuery { Id = Teacher.Id });

                return TeacherResponseResult<GetTeacherByIdDto>.Success(new GetTeacherByIdDto(), "ADDED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                await _userManager.DeleteAsync(user.Value);

                var validationErrors = new List<GradeX.Application.Common.Response.ValidationError>
                {
                    new GradeX.Application.Common.Response.ValidationError
                    {
                        ErrorMessage = ex.Message
                    }
                };

                return TeacherResponseResult<GetTeacherByIdDto>.ValidationError(validationErrors, ex.Message);
            }
        }
    }

}