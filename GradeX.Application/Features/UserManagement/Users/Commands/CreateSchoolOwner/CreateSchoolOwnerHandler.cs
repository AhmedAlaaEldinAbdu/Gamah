using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateSchoolOwner
{
    public class CreateSchoolOwnerHandler : IRequestHandler<CreateSchoolOwnerCommand, ResponseResult<SchoolOwnerDto>>
    {

        private readonly IUserRegistration _userRegistration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOTPService _oTPService;

        public CreateSchoolOwnerHandler(IUserRegistration userRegistration, IUnitOfWork unitOfWork, IOTPService oTPService)
        {
            _userRegistration = userRegistration;
            _unitOfWork = unitOfWork;
            _oTPService = oTPService;
        }

        public async Task<ResponseResult<SchoolOwnerDto>> Handle(
            CreateSchoolOwnerCommand request,
            CancellationToken cancellationToken)
        {

            var dto = new UserRegisterDto
            {
                FullName = request.FullName,
                Email = request.Email,
                LKCountryId = request.LKCountryId,
                CountryCode = request.CountryCode,
                PhoneNumber = request.PhoneNumber,
                Password = request.Password,
                ConfiremPassword = request.ConfiremPassword,
                UserType = UserType.SchoolOwner

            };


            // 3. Create user entity
            var user = await _userRegistration.RegisterUserAsync(dto);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<SchoolOwnerDto>.Error(errors);
            }


            var schoolOwner = new Domain.Entities.SchoolOwners.SchoolOwner
            {
                UserId = user.Value.Id
            };

            await _unitOfWork.Repository<Domain.Entities.SchoolOwners.SchoolOwner>().AddAsync(schoolOwner);
            await _oTPService.ResendOtpAsync(user.Value.PhoneNumber, user.Value.CountryCode);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            var schoolOwnerResponse = new SchoolOwnerDto
            {
                Id = user.Value.Id,
                FullName = user.Value.FullName,
                Email = user.Value.Email,
                PhoneNumber = user.Value.PhoneNumber,
                LKCountryId = user.Value.LKCountryId,
                CountryCode=user.Value.CountryCode,
            };

            // 7. Success
            return ResponseResult<SchoolOwnerDto>.Success(schoolOwnerResponse);
        }
    }
}