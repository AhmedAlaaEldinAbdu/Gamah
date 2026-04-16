
namespace GradeX.Application.Features.Customers.Queries.GetById
{
    public class GetCustomerByIdHandler(IUnitOfWork _unitOfWork,ICurrentLanguage _currentLanguage, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetCustomerByIdQuery, ResponseResult<CustomerDto>>
    {


        public async Task<ResponseResult<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = _currentLanguage.Language;

                var entity = await _unitOfWork.Repository<Customer>()
                            .GetAllAsTracking(x => x.Id == request.Id)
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
                                Email = x.Email,
                                LKCountryId = x.LKCountryId,
                                NationalId = x.NationalId,
                                Neighborhood = x.Neighborhood,
                                RegionId = x.RegionId,
                                PhoneNumber = x.PhoneNumber,
                                lKCountries = lang.Localize(x.lKCountries.ArabicName, x.lKCountries.EnglishName),
                                Region = lang.Localize(x.Region.ArabicName, x.Region.EnglishName),
                                GradeId = x.GradeId,
                                GradeName = lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                                ClassroomId = x.ClassroomId,
                                ClassroomName = lang.Localize(x.Classroom.Name, x.Classroom.NameEn)

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<CustomerDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<CustomerDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}