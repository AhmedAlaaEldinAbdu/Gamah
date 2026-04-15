using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Application.Features.School.School.Contract.Command.Create
{
    public class CreateSchoolContractHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentUser _currentUser)
        : IRequestHandler<CreateSchoolContractCommand, ResponseResult<Guid>>
    {
        public Task<ResponseResult<Guid>> Handle(CreateSchoolContractCommand request, CancellationToken cancellationToken)
        {

            throw new NotImplementedException();
        }
    }
}
