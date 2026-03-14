

using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Query.GetById
{
    public class GetStudentDelegationByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetStudentDelegationByIdQuery, ResponseResult<StudentDelegationDto>>
    {
        public async Task<ResponseResult<StudentDelegationDto>> Handle(GetStudentDelegationByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>()
                     .GetAllAsTracking(x => x.Id == request.Id)
                     .Select(x => new StudentDelegationDto()
                     {
                         Id = x.Id,
                         StudentId = x.StudentId,
                         DrivingLicenseImagePath = x.DrivingLicenseImagePath,
                         CarPlateLetters = x.CarPlateLetters,
                         CarPlateNumbers = x.CarPlateNumbers,
                         FullName = x.FullName,
                         IdentityImagePath = x.IdentityImagePath,
                         MobileNumber = x.MobileNumber,
                         OtherPersonName = x.OtherPersonName,
                         PersonType = x.PersonType ,
                         IdentityNumber = x.IdentityNumber,
                         EndDate = x.EndDate,
                         StartDate = x.StartDate,
                         DurationType = x.DurationType,
                     })
                     .FirstOrDefault();

            return ResponseResult<StudentDelegationDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
