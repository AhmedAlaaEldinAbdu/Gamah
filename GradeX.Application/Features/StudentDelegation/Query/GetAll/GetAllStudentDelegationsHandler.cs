using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Query.GetAll
{
    public class GetAllStudentDelegationsHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllStudentDelegationsQuery, ResponseResult<GetAllStudentDelegationsResponse>>
    {
        public async Task<ResponseResult<GetAllStudentDelegationsResponse>> Handle(GetAllStudentDelegationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var list = _unitOfWork.Repository<Domain.Entities.Students.StudentDelegation>()
                    .GetAllAsTracking(x => x.StudentId == request.StudentId , request.Request.PageIndex , request.Request.PageSize , ref pagination)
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
                        PersonType = x.PersonType,
                        IdentityNumber = x.IdentityNumber,
                        EndDate = x.EndDate,
                        StartDate = x.StartDate,
                        DurationType = x.DurationType,
                    })
                    .ToList();

            var response = new GetAllStudentDelegationsResponse(){

                StudentDelegations = list,
                PageSize = pagination.PageSize,
                PageIndex = pagination.PageIndex,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages, 
            };
            return ResponseResult<GetAllStudentDelegationsResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
