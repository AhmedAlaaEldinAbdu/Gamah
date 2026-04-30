using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Users.Commands.CreateSchoolOwner;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using static GradeX.Domain.Constants.PermissionConstants;

namespace GradeX.Application.Features.LookUps.LKAttachments
{
    public class GetLKAttachmentsCommand : IRequest<ResponseResult<List< LKAttachmentDto>>>
    {
    }

    public class GetLKAttachmentsHandler : IRequestHandler<GetLKAttachmentsCommand, ResponseResult<List<LKAttachmentDto>>>
    {

        private readonly IUserRegistration _userRegistration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOTPService _oTPService;
        private readonly UrlHelperService _urlHelperService;

        public GetLKAttachmentsHandler(IUserRegistration userRegistration, IUnitOfWork unitOfWork, IOTPService oTPService, UrlHelperService urlHelperService)
        {
            _userRegistration = userRegistration;
            _unitOfWork = unitOfWork;
            _oTPService = oTPService;
            _urlHelperService = urlHelperService;
        }

        public async Task<ResponseResult<List<LKAttachmentDto>>> Handle(
            GetLKAttachmentsCommand request,
            CancellationToken cancellationToken)
        {

           

        var LKAttachment =  await _unitOfWork.Repository<Domain.Entities.LookUps.LKAttachment>().GetAllNoTracking()
                .Select(x=> new LKAttachmentDto
                {
                    Id = x.Id,
                    Url = _urlHelperService.ToFullUrl(x.Url ?? null)
                }).ToListAsync(cancellationToken);
            

            // 7. Success
            return ResponseResult<List< LKAttachmentDto>>.Success(LKAttachment);
        }
    }

}
