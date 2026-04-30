using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.Login
{
    public class LoginLandingCommand : IRequest<ResponseResult<LoginLandingDto>>
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public UserType UserType { get; set; }
        public Guid? AttachmentId { get; set; }
    }
    public class LoginLandingCommandHandler
        : IRequestHandler<LoginLandingCommand, ResponseResult<LoginLandingDto>>
    {

        private readonly ILoginService _loginService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly UrlHelperService _urlHelperService;

        public LoginLandingCommandHandler(ILoginService loginService, UserManager<ApplicationUser> userManager, UrlHelperService urlHelperService)
        {
            _loginService = loginService;
            _userManager = userManager;
            _urlHelperService = urlHelperService;
        }

        public async Task<ResponseResult<LoginLandingDto>> Handle(
            LoginLandingCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _loginService.LoginAsync(new LoginRequestDTO
            {
                PhoneNumber = request.PhoneNumber,
                Password = request.Password,
                CountryCode = request.CountryCode,
                UserType=request.UserType,
            });

            if (!result.IsSuccess)
            {
                var errors = string.Join(", ", result.Errors);
                return ResponseResult<LoginLandingDto>.Error(errors);
            }

            var user = await _userManager.Users
         .FirstOrDefaultAsync(u => u.Id == result.Value.UserId);

            if (request.AttachmentId != null && request.AttachmentId != Guid.Empty)
            {
                user.LKAttachmentId = request.AttachmentId;

                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    return ResponseResult<LoginLandingDto>.Error(
                        string.Join(", ", updateResult.Errors.Select(e => e.Description))
                    );
                }
            }

            // Reload with attachment
            user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == result.Value.UserId);


            var response = new LoginLandingDto
            {
                Token = result.Value.Token,
                AttachmentId = user?.LKAttachmentId,
                Url = _urlHelperService.ToFullUrl(user?.LKAttachment?.Url ?? null) ,
            };

            return ResponseResult<LoginLandingDto>.Success(response, "Login successfully");
        }
    }
}