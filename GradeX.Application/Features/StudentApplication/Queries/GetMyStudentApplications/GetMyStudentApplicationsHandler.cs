
using GradeX.Application.Features.StudentApplication.Dtos;
using RazorLight.Extensions;

namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetMyStudentApplicationsHandler(IUnitOfWork _unitOfWork,ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetMyStudentApplicationsQuery, ResponseResult<GetMyStudentApplicationsDto>>
    {


        public async Task<ResponseResult<GetMyStudentApplicationsDto>> Handle(GetMyStudentApplicationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId=_currentUser.Id;
            var lang = request.Language?.ToLower() ?? "ar";

            var items = _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                       .GetAllAsTracking(x=>x.CreatedById==UserId, request.PageIndex, request.PageSize, ref pagination)
                       .Select(x => new StudentApplicationDto
                       {
                           Id = x.Id,
                           StudentId = x.StudentId,
                           SchoolBrancheId = x.SchoolBrancheId,
                           SchoolName = lang == "en" ? x.SchoolBranche.School.NameEn : x.SchoolBranche.School.NameAr,
                           SecondName = x.Student.SecondName,
                           FirstName = x.Student.FirstName,
                           ThirdName = x.Student.ThirdName,
                           FourthName = x.Student.FourthName,
                           GradeId = x.GradeId,
                           GradeName = lang == "en" ? x.Grade.NameEn : x.Grade.NameAr,
                           GuardianName = x.GuardianName,
                           Status = x.Status,
                           StudentPhotoPath = x.StudentPhotoPath,
                           HasPreviousSchool = x.HasPreviousSchool,
                           PreviousSchoolName = x.PreviousSchoolName,
                           GuardianIdentityPath = x.GuardianIdentityPath,
                           lKPaymentMethodId = x.lKPaymentMethodId,
                           EducationalCustodyPath = x.EducationalCustodyPath,
                           Total = x.Total,
                           TuitionFeesId = x.TuitionFeesId,
                           TuitionAmount = x.TuitionFees.TuitionAmount,
                           PaymentMethod = lang == "en" ? x.lKPaymentMethod.EnglishName : x.lKPaymentMethod.ArabicName,
                           VaccinationCertificatePath = x.VaccinationCertificatePath,
                           RelationshipType = x.RelationshipType,
                           LastEducationCertificatePath = x.LastEducationCertificatePath,
                           Services = x.TuitionFees.Services.Select(x => lang == "en" ? x.NameEn : x.NameAr).ToList(),
                           Offers = x.StudentApplicationOffers.Select(o => new StudentOffer
                           {
                               Id = o.OfferId,
                               OfferType = o.Offer.OfferType,
                               Amount = o.Offer.Amount,
                               Name = lang == "en" ? o.Offer.NameEn : o.Offer.NameAr,
                               Percentage = o.Offer.Percentage,


                           }).ToList(),
                           PaidServices = x.StudentAspplicationPaidService.Select(s => new StudentPaidService
                           {
                               Id = s.TuitionFeesPaidServiceId,
                               Name = lang == "en" ? s.TuitionFeesPaidService.NameEn : s.TuitionFeesPaidService.NameAr,
                               Amount = s.TuitionFeesPaidService.Amount,

                           }).ToList(),

                       })
                        .ToList();



            var response = new GetMyStudentApplicationsDto
            {
                StudentApplicationDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetMyStudentApplicationsDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}