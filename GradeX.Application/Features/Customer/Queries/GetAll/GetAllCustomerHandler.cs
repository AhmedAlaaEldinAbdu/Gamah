
namespace GradeX.Application.Features.Customers.Queries.GetAll
{
    public class GetAllCustomerHandler(IUnitOfWork _unitOfWork,ICurrentLanguage _currentLanguage, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllCustomersQuery, ResponseResult<GetAllCustomerDto>>
    {


        public async Task<ResponseResult<GetAllCustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;


            var items = _unitOfWork.Repository<Customer>()
                       .GetAllAsTracking(x=>
                       x.SchoolBranchId == request.SchoolBranchId
                      && (string.IsNullOrEmpty(request.Search) ||x.Name.Contains(request.Search) ),
                       request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new CustomerDto
                      {
                          Id = x.Id,
                          SchoolBranchId = x.SchoolBranchId,
                          StudentId = x.StudentId,
                          Name = x.Name,
                          StreetNo = x.StreetNo,
                          AdditionalAreaCode = x.AdditionalAreaCode,
                          AdditionalPhoneNumber = x.AdditionalPhoneNumber,
                          AreaCode = x.AreaCode,
                          BuldingNo = x.BuldingNo,
                          CustomerType = x.CustomerType,
                          Email=x.Email,
                          LKCountryId= x.LKCountryId,
                          NationalId= x.NationalId,
                          Neighborhood=x.Neighborhood,
                          RegionId= x.RegionId,
                          PhoneNumber= x.PhoneNumber,
                          lKCountries= lang.Localize(x.lKCountries.ArabicName,x.lKCountries.EnglishName),
                          Region = lang.Localize(x.Region.ArabicName, x.Region.EnglishName),
                          GradeId=x.GradeId,
                          GradeName= lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                          ClassroomId=x.ClassroomId,
                          ClassroomName= lang.Localize(x.Classroom.Name, x.Classroom.NameEn)



                      })
                        .ToList();





            var response = new GetAllCustomerDto
            {
                CustomerDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllCustomerDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}