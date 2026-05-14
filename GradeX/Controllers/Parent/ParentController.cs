using GradeX.Application.Features.Parent.Command.ChangePasswoed;
using GradeX.Application.Features.Parent.Command.ConfiremOtp;
using GradeX.Application.Features.Parent.Command.Login;
using GradeX.Application.Features.Parent.Command.Registration;
using GradeX.Application.Features.Parent.Command.ResendOtp;
using GradeX.Application.Features.Parent.Command.ResetPassword;
using GradeX.Application.Features.Parent.Command.Update;
using GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Create;
using GradeX.Application.Features.Parent.ParentFavoriteSchool.Command.Delete;
using GradeX.Application.Features.Parent.Query.GetAllBySchoolBranchId;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;

namespace GradeX.Controllers.Parent
{
    [Route("api/[controller]")]
    [ApiController]

    public class ParentController : BaseController
    {
        [AllowAnonymous]

        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserRegisterDto Dto)
        {
            var result = await _mediator.Send(new RegistrationParentCommand { UserRegisterDto = Dto });
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDTO Dto)
        {
            var result = await _mediator.Send(new LoginParentCommand { DTO = Dto });
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("ResendOtp")]
        public async Task<IActionResult> ResendOtp(ResendOtpCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("ConfiremOtp")]
        public async Task<IActionResult> ConfiremOtp(ConfiremOtpCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto)
        {
            var result = await _mediator.Send(new ChangePasswordCommand { DTO = dto });
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDTO dto)
        {
            var result = await _mediator.Send(new ResetPasswordCommand { dTO = dto });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromForm] UpdateParentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("GetParentProfile")]
        public async Task<IActionResult> GetParentProfile()
        {
            var result = await _mediator.Send(new GetParentByIdQuery());

            return Ok(result);
        }


        [HttpPost("LikeFavoriteSchoolBranch")]
        public async Task<IActionResult> FavoriteSchoolBranch(CreateParentFavoriteSchoolCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("DisLikeFavoriteSchoolBranch")]
        public async Task<IActionResult> FavoriteSchoolBranch([FromForm] DeleteParentFavoriteSchoolCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("by-branchId/{schoolBranchId}")]
        public async Task<IActionResult> GetParentBySchoolBranchId(Guid schoolBranchId, int pageSize, int pageIndex)
        {
            var result = await _mediator.Send(new GetAllParentBySchoolBranchIdQuery() { PageNumber = pageIndex , PageSize = pageSize , SchoolBranchId = schoolBranchId});

            return Ok(result);
        }
    }
}
